using VeLang.Data;

namespace VeLang.Core;

/// <summary>Hôm nay là ngày gì: mùa nào, mưa hay nắng, thuyền có ghé không. Mọi thứ viết sẵn trong JSON nên không cần số ngẫu nhiên.</summary>
internal sealed class CalendarSystem(GameData data, GameState state)
{
    public string Season => data.ThoiTiet.SeasonOf(state.Ngay);

    /// <summary>Hôm nay là ngày đầu của một mùa mới.</summary>
    public bool SeasonJustChanged => state.Ngay > 1 && data.ThoiTiet.SeasonOf(state.Ngay - 1) != Season;

    public bool IsRaining => RainsOn(state.Ngay);

    public bool RainsOn(int day) => IsListed(data.ThoiTiet.NgayMua, day);

    public bool BoatIsHere => IsListed(data.Thuyen.NgayGhe, state.Ngay);

    /// <summary>Ngày thuyền ghé kế tiếp, không tính hôm nay. Null nếu thuyền không bao giờ ghé.</summary>
    public int? NextBoatDay => NextListed(data.Thuyen.NgayGhe);

    /// <summary>Hôm nay chợ này họp phiên.</summary>
    public bool IsMarketDay(PhienCho market) => IsListed(market.NgayHop, state.Ngay);

    /// <summary>Ngày họp phiên kế tiếp của chợ này, không tính hôm nay.</summary>
    public int? NextMarketDay(PhienCho market) => NextListed(market.NgayHop);

    /// <summary>Hôm nay là ngày thứ mấy kể từ chuyến thuyền gần nhất, hoặc từ đầu ván; ngày thuyền ghé là 1.</summary>
    public int DaysSinceBoat
    {
        get
        {
            int day = state.Ngay;
            while (day > 1 && !IsListed(data.Thuyen.NgayGhe, day)) day--;
            return state.Ngay - day + 1;
        }
    }

    public bool IsInSeason(Cay crop) => crop.Mua.Contains(Season);

    /// <summary>
    /// Thuyền đang bán hạt này không: gieo hôm nay còn kịp chín, hoặc là hạt của mùa sau mà từ nay tới lúc sang mùa không còn chuyến
    /// nào. Nhờ vậy không ai mua nhầm hạt sắp bị nhổ, và sáng đầu mùa đã có cái mà gieo.
    /// </summary>
    public bool IsSeedOnSale(Cay crop)
    {
        int nextSeason = state.Ngay - data.ThoiTiet.DayOfSeason(state.Ngay) + 1 + data.ThoiTiet.SoNgayMotMua;
        return CanRipen(crop, state.Ngay) || !(NextBoatDay <= nextSeason) && CanRipen(crop, nextSeason);
    }

    /// <summary>Gieo ngày này, đêm nào cũng đủ nước thì chín trước khi hết mùa của nó.</summary>
    private bool CanRipen(Cay crop, int day) => Enumerable.Range(day, crop.SoDemChin).All(d => crop.Mua.Contains(data.ThoiTiet.SeasonOf(d)));

    private int? NextListed(IReadOnlyDictionary<string, IReadOnlyList<int>> daysOfSeasons)
    {
        for (int day = state.Ngay + 1; day <= state.Ngay + data.ThoiTiet.SoNgayMotMua * data.ThoiTiet.CacMua.Count; day++)
            if (IsListed(daysOfSeasons, day)) return day;
        return null;
    }

    /// <summary>Ngày trong mùa đếm từ 1. Hết mùa thì đếm lại.</summary>
    private bool IsListed(IReadOnlyDictionary<string, IReadOnlyList<int>> daysOfSeasons, int day) =>
        daysOfSeasons.TryGetValue(data.ThoiTiet.SeasonOf(day), out IReadOnlyList<int>? days) && days.Contains(data.ThoiTiet.DayOfSeason(day));
}
