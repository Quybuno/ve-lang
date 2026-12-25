using VeLang.Data;

namespace VeLang.Core;

/// <summary>Còn thiếu gì để lên một cấp.</summary>
/// <param name="LevelId">Cấp sắp lên.</param>
/// <param name="Households">Số hộ mới còn thiếu.</param>
/// <param name="Buildings">Số công trình còn thiếu của từng loại, chỉ gồm loại còn thiếu.</param>
public sealed record LevelGap(string LevelId, int Households, IReadOnlyDictionary<string, int> Buildings);

/// <summary>
/// Cấp làng, mục 4.4 của GDD. Suy thẳng từ số hộ và công trình đã xong nên không lưu riêng; cả hai chỉ đổi qua đêm,
/// nên làng chỉ lên cấp vào buổi sáng.
/// </summary>
internal sealed class LevelSystem(GameData data, GameState game)
{
    /// <summary>Đếm từ 1. Cấp đầu tiên không có điều kiện.</summary>
    public int LevelOf(string village) => data.CapLang.TakeWhile(level => Gap(level, village) is { Households: 0, Buildings.Count: 0 }).Count();

    public LevelGap? Next(string village) => data.CapLang.ElementAtOrDefault(LevelOf(village)) is { } next ? Gap(next, village) : null;

    private LevelGap Gap(CapLang level, string village)
    {
        TrangThaiVung[] regions = [.. game.VungList.Where(v => v.LangId == village)];
        int households = regions.Sum(v => v.DanLang.Where(p => data.DanLang[p.Loai].VeKhi != null).DistinctBy(p => p.Nha).Count());
        IEnumerable<KeyValuePair<string, int>> missing = level.CongTrinh
            .Select(need => KeyValuePair.Create(need.Key, need.Value - regions.Sum(v => v.CongTrinh.Count(c => c.Loai == need.Key && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua)))));
        return new LevelGap(level.Id, Math.Max(0, level.HoMoi - households), new OrderedDictionary<string, int>(missing.Where(m => m.Value > 0)));
    }
}
