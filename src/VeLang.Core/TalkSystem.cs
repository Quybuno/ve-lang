using VeLang.Data;

namespace VeLang.Core;

/// <summary>Người đang đứng trước mặt có gì để nói.</summary>
/// <param name="Lines">Id các câu hợp với lúc này, câu đáng nói nhất đứng đầu. Chỉ rỗng khi người chơi là khách từ làng khác.</param>
/// <param name="Relic">Món đồ cũ trong túi mà người này muốn xem, null nếu không có.</param>
/// <param name="Tool">Công cụ người này đang muốn tặng, null nếu không có.</param>
/// <param name="Gift">Món trên tay tặng được cho người này hôm nay, null nếu không có.</param>
/// <param name="FestivalGifts">Những thứ người này đang nhận góp cho hội sắp tới, chưa góp. Kho hoặc tiền có thể chưa đủ.</param>
/// <param name="Requests">Những lời nhờ người này đã dán mà chưa ai giúp. Kho có thể chưa đủ.</param>
public sealed record Conversation(string VillagerId, IReadOnlyList<string> Lines, string? Relic, string? Tool, string? Gift, IReadOnlyList<GopHoi> FestivalGifts, IReadOnlyList<LoiNho> Requests);

/// <summary>Bắt chuyện với dân làng, và đưa đồ cũ để nghe chuyện người từng ở đó.</summary>
internal sealed class TalkSystem(GameData data, GameState game, TrangThaiVung state, CalendarSystem calendar, BagSystem bag, VillagerSystem villagers, FriendshipSystem friends, FestivalSystem festivals, RequestSystem requests, List<IGameEvent> events)
{
    /// <summary>Null nếu trên ô này không có ai để nói chuyện.</summary>
    public Conversation? At(Tile t)
    {
        if (PersonAt(t) is not { } person) return null;
        DanLang def = data.DanLang[person.Loai];
        return new Conversation(def.Id, [.. def.Loi!.Where(l => l.Khi is not { } when || Fits(when, person)).Select(l => l.Id)],
            game.NguoiChoi.TuiList.Find(s => Wants(def, s.Mon))?.Mon, ToolFrom(person),
            game.NguoiChoi.Tay is { } hand && friends.Accepts(def.Id, hand.Mon) ? hand.Mon : null, festivals.OpenGifts(def.Id), [.. requests.Open.Where(r => r.Nguoi == def.Id)]);
    }

    public TrangThaiDanLang? PersonAt(Tile t) =>
        state.DanLangList.Find(v => (v.O == t || v.OToi == t) && data.DanLang[v.Loai].Loi != null && !villagers.IsHome(v));

    public bool CanGive(Tile t, string item) => PersonAt(t) is { } person && Wants(data.DanLang[person.Loai], item) && bag.Has(item);

    /// <summary>Chỉ gọi khi <see cref="CanGive"/>.</summary>
    /// <returns>Đồ người ấy cho lại, rỗng nếu không cho gì.</returns>
    public IReadOnlyDictionary<string, int> Give(string item)
    {
        bag.Take(item, 1);
        if (!game.DoCuDaTraoList.Contains(item)) game.DoCuDaTraoList.Add(item);
        return data.DanLang.Values.First(d => Wants(d, item)).DapLe?.GetValueOrDefault(item) ?? new Dictionary<string, int>();
    }

    public bool CanGift(Tile t, string item) => PersonAt(t) is { } person && friends.Accepts(person.Loai, item);

    /// <summary>Chỉ gọi khi <see cref="CanGift"/>, và món đã rời tay người chơi.</summary>
    public void Gift(Tile t, string item) => friends.Receive(PersonAt(t)!.Loai, item);

    public bool CanTakeTool(Tile t, string tool) => PersonAt(t) is { } person && ToolFrom(person) == tool;

    /// <summary>Chỉ gọi khi <see cref="CanTakeTool"/>.</summary>
    public void TakeTool(Tile t, string tool)
    {
        game.CongCuList.Add(tool);
        events.Add(new ToolGiven(PersonAt(t)!.Loai, tool));
    }

    /// <summary>Tới ngày thì món quà cứ chờ đó, không có hạn.</summary>
    private string? ToolFrom(TrangThaiDanLang person) =>
        data.DanLang[person.Loai].Tang?.FirstOrDefault(g => !game.CongCuList.Contains(g.CongCu) && game.Ngay >= person.NgayVe + g.SauNgay)?.CongCu;

    private static bool Wants(DanLang person, string item) => person.NhanDoCu?.Contains(item) == true;

    private bool Fits(KhiNao when, TrangThaiDanLang person)
    {
        TrangThaiVung[] village = [.. game.VungList.Where(v => v.LangId == state.LangId)];
        TrangThaiCongTrinh[] buildings = [.. village.SelectMany(v => v.CongTrinhList)];
        bool IsDone(TrangThaiCongTrinh c) => data.CongTrinh[c.Loai].IsFinished(c.DemDaQua);
        bool LivesHere(string id) => village.Any(v => v.DanLangList.Exists(p => p.Loai == id));

        int day = when.TrongMua == null ? game.Ngay : data.ThoiTiet.DayOfSeason(game.Ngay);
        return !(day < when.TuNgay) && !(day > when.DenNgay)
            && (!when.Mua || calendar.IsRaining)
            && (!when.Thuyen || calendar.BoatIsHere)
            && (when.TrongMua is not { } season || season == calendar.Season)
            && (!when.DangDung || !buildings.All(IsDone))
            && (when.CoCongTrinh is not { } built || buildings.Any(c => c.Loai == built && IsDone(c)))
            && (when.ChuaCoCongTrinh is not { } missing || buildings.All(c => c.Loai != missing))
            && (when.CoNguoi is not { } here || LivesHere(here))
            && (when.ChuaCoNguoi is not { } absent || !LivesHere(absent))
            && (when.DaTrao is not { } given || game.DoCuDaTraoList.Contains(given))
            && !(friends.LevelOf(person.Loai) < when.ThanThiet)
            && (when.Hoi is not { } today || festivals.IsToday(today))
            && (when.TruocHoi is not { } tomorrow || festivals.IsTomorrow(tomorrow))
            && (!when.GanThuThich || LivesNear(person, data.DanLang[person.Loai].ThichGan!));
    }

    private bool LivesNear(TrangThaiDanLang person, string building)
    {
        TrangThaiCongTrinh house = state.CongTrinhList.Find(c => c.Id == person.Nha)!;
        Tile door = data.CongTrinh[house.Loai].DoorAt(house.O);
        return state.CongTrinhList.Exists(c => c.Loai == building && data.CongTrinh[building].IsFinished(c.DemDaQua) && data.CongTrinh[building].AccessAt(c.O) is var other
            && Math.Max(Math.Abs(other.X - door.X), Math.Abs(other.Y - door.Y)) <= data.CanBang.ThanThiet.TamThichGan);
    }
}
