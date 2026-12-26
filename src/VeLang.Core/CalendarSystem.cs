using VeLang.Data;

namespace VeLang.Core;

/// <summary>Hôm nay là ngày gì: mùa nào, mưa hay nắng, thuyền có ghé không. Mọi thứ viết sẵn trong JSON nên không cần số ngẫu nhiên.</summary>
internal sealed class CalendarSystem(GameData data, GameState state)
{
    /// <summary>Chưa làm đổi mùa, nên năm nào cũng chỉ có mùa đầu tiên.</summary>
    public string Season => RuleIds.Seasons[0];

    public bool IsRaining => IsListed(data.ThoiTiet.NgayMua, state.Ngay);

    public bool BoatIsHere => IsListed(data.Thuyen.NgayGhe, state.Ngay);

    /// <summary>Ngày thuyền ghé kế tiếp, không tính hôm nay. Null nếu thuyền không bao giờ ghé.</summary>
    public int? NextBoatDay
    {
        get
        {
            for (int day = state.Ngay + 1; day <= state.Ngay + data.ThoiTiet.SoNgayMotMua; day++)
                if (IsListed(data.Thuyen.NgayGhe, day)) return day;
            return null;
        }
    }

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

    /// <summary>Ngày trong mùa đếm từ 1. Hết mùa thì đếm lại.</summary>
    private bool IsListed(IReadOnlyDictionary<string, IReadOnlyList<int>> daysOfSeasons, int day) =>
        daysOfSeasons.TryGetValue(Season, out IReadOnlyList<int>? days) && days.Contains((day - 1) % data.ThoiTiet.SoNgayMotMua + 1);
}
