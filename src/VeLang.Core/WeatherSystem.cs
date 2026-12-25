using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mùa và trời hôm nay. Ngày mưa viết sẵn trong JSON nên không cần số ngẫu nhiên.</summary>
internal sealed class WeatherSystem(GameData data, GameState state)
{
    /// <summary>Chưa làm đổi mùa, nên năm nào cũng chỉ có mùa đầu tiên.</summary>
    public string Season => RuleIds.Seasons[0];

    public bool IsRaining => data.ThoiTiet.NgayMua.TryGetValue(Season, out IReadOnlyList<int>? days) && days.Contains(DayOfSeason);

    /// <summary>Đếm từ 1. Hết mùa thì đếm lại.</summary>
    private int DayOfSeason => (state.Ngay - 1) % data.ThoiTiet.SoNgayMotMua + 1;
}
