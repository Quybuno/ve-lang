using VeLang.Data;

namespace VeLang.Core;

/// <summary>Lúc này có đúng một điều kiện <see cref="KhiNao"/> không. Dùng chung cho câu nói khi bắt chuyện và chuyện nối kỳ.</summary>
internal sealed class ConditionSystem(GameData data, GameState game, TrangThaiVung state, CalendarSystem calendar, FriendshipSystem friends, FestivalSystem festivals)
{
    /// <param name="person">Người sẽ nói câu ấy. Null khi điều kiện không nói về riêng ai, như của dấu lạ.</param>
    public bool Fits(KhiNao when, TrangThaiDanLang? person)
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
            && (person == null || !(friends.LevelOf(person.Loai) < when.ThanThiet))
            && !((game.SoCa?.Count ?? 0) < when.SoLoai)
            && (when.DaCau is not { } caught || game.SoCaList.Exists(f => f.Mon == caught))
            && (when.ChuaCau is not { } uncaught || game.SoCaList.TrueForAll(f => f.Mon != uncaught))
            && (when.Hoi is not { } today || festivals.IsToday(today))
            && (when.TruocHoi is not { } tomorrow || festivals.IsTomorrow(tomorrow))
            && (!when.GanThuThich || person != null && LivesNear(person, data.DanLang[person.Loai].ThichGan!));
    }

    private bool LivesNear(TrangThaiDanLang person, string building)
    {
        TrangThaiCongTrinh house = state.CongTrinhList.Find(c => c.Id == person.Nha)!;
        Tile door = data.CongTrinh[house.Loai].DoorAt(house.O);
        return state.CongTrinhList.Exists(c => data.ListedAs(c.Loai) == building && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua) && data.CongTrinh[c.Loai].AccessAt(c.O) is var other
            && Math.Max(Math.Abs(other.X - door.X), Math.Abs(other.Y - door.Y)) <= data.CanBang.ThanThiet.TamThichGan);
    }
}
