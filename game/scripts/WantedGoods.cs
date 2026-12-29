using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Món treo trên biển gỗ trước kho: thứ đang thiếu nhiều nhất cho công trình người chơi xem gần nhất ở màn dựng nhà.</summary>
public sealed class WantedGoods(GameData data, ISimulation sim)
{
    private const int Most = 3;

    /// <summary>Công trình vừa xem ở màn dựng nhà. Null khi chưa xem gì, hoặc vừa đặt xong.</summary>
    public string? Viewed { get; set; }

    /// <summary>Rỗng khi đã đủ hàng, hoặc không còn gì để dựng.</summary>
    public IReadOnlyList<string> Items() => (Viewed ?? FirstNotBuilt()) is not { } building ? []
        : [.. sim.Missing(building).OrderByDescending(m => m.Value).Take(Most).Select(m => m.Key)];

    private string? FirstNotBuilt()
    {
        HashSet<string> built = [.. sim.State.Vung.Where(v => v.LangId == sim.Region.LangId).SelectMany(v => v.CongTrinh).Select(c => data.ListedAs(c.Loai))];
        return data.CanBang.DungDuoc.FirstOrDefault(id => data.CongTrinh[id].CapLang <= sim.Level && !built.Contains(id));
    }
}
