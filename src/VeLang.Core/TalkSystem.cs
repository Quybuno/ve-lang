using VeLang.Data;

namespace VeLang.Core;

/// <summary>Người đang đứng trước mặt có gì để nói.</summary>
/// <param name="Lines">Id các câu hợp với lúc này, câu đáng nói nhất đứng đầu. Chỉ rỗng khi người chơi là khách từ làng khác.</param>
/// <param name="Relic">Món đồ cũ trong túi mà người này muốn xem, null nếu không có.</param>
/// <param name="Tool">Công cụ người này đang muốn tặng, null nếu không có.</param>
/// <param name="Gift">Món trên tay tặng được cho người này hôm nay, null nếu không có.</param>
/// <param name="FestivalGifts">Những thứ người này đang nhận góp cho hội sắp tới, chưa góp. Kho hoặc tiền có thể chưa đủ.</param>
/// <param name="Requests">Những lời nhờ người này đã dán mà chưa ai giúp. Kho có thể chưa đủ.</param>
/// <param name="Meal">Người này thấy người chơi đói nên đang mời một bát.</param>
/// <param name="Shift">Buổi giúp người này mời hay đang dở, null nếu họ không có việc nhờ.</param>
/// <param name="Tags">Số thẻ công của người này đang treo ở hiên.</param>
/// <param name="CanSpend">Đưa lại một thẻ được ngay lúc này.</param>
public sealed record Conversation(string VillagerId, IReadOnlyList<string> Lines, string? Relic, string? Tool, string? Gift, IReadOnlyList<GopHoi> FestivalGifts, IReadOnlyList<LoiNho> Requests, bool Meal = false,
    ShiftNow? Shift = null, int Tags = 0, bool CanSpend = false);

/// <summary>Bắt chuyện với dân làng, và đưa đồ cũ để nghe chuyện người từng ở đó.</summary>
internal sealed class TalkSystem(GameData data, GameState game, TrangThaiVung state, BagSystem bag, VillagerSystem villagers, FriendshipSystem friends, FestivalSystem festivals, RequestSystem requests, ConditionSystem conditions, LivingVillageSystem living, List<IGameEvent> events)
{
    /// <summary>Null nếu trên ô này không có ai để nói chuyện.</summary>
    public Conversation? At(Tile t)
    {
        if (PersonAt(t) is not { } person) return null;
        DanLang def = data.DanLang[person.Loai];
        if (living.CamperAt(state, t) != null && !state.DanLangList.Contains(person))
        {
            string[] lines = [.. def.LoiLeu ?? []];
            return WithShift(new Conversation(def.Id, lines.Length == 0 ? [] : [.. lines.Skip(game.Ngay % lines.Length), .. lines.Take(game.Ngay % lines.Length)],
                Relic: null, Tool: null, game.NguoiChoi.Tay is { } held && friends.Accepts(def.Id, held.Mon) ? held.Mon : null, FestivalGifts: [], Requests: []));
        }
        return WithShift(new Conversation(def.Id, [.. def.Loi!.Where(l => l.Khi is not { } when || conditions.Fits(when, person)).Select(l => l.Id)],
            game.NguoiChoi.TuiList.Find(s => Wants(def, s.Mon))?.Mon, ToolFrom(person),
            game.NguoiChoi.Tay is { } hand && friends.Accepts(def.Id, hand.Mon) ? hand.Mon : null, festivals.OpenGifts(def.Id), [.. requests.Open.Where(r => r.Nguoi == def.Id)]));
    }

    private Conversation WithShift(Conversation c) =>
        c with { Shift = living.ShiftFor(c.VillagerId), Tags = living.TagsOf(c.VillagerId), CanSpend = living.CanSpend(c.VillagerId) };

    public TrangThaiDanLang? PersonAt(Tile t) =>
        state.DanLangList.Find(v => (v.O == t || v.OToi == t) && data.DanLang[v.Loai].Loi != null && !villagers.IsHome(v))
        // Người ở lều chưa là dân làng: dựng tạm một người để trò chuyện, tặng quà như thường.
        ?? (living.CamperAt(state, t) is { } camper ? new TrangThaiDanLang(camper.Loai, nha: 0, camper.O, camper.OToi, camper.BuocDi, moiVe: false, viec: null, ngayVe: game.Ngay) : null);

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
        data.DanLang[person.Loai].Tang?.FirstOrDefault(g => !game.CongCuList.Contains(g.CongCu) && game.Ngay >= person.NgayVe + g.SauNgay && game.SoCaList.Count >= g.SoLoai)?.CongCu;

    private static bool Wants(DanLang person, string item) => person.NhanDoCu?.Contains(item) == true;
}
