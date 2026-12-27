using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Cây cỏ làm cảnh trong <c>canh_vat.json</c>: suy từ bản đồ, không nằm trong trạng thái. Có nhà cửa hay cây lấy được ở đó thì nhường chỗ.</summary>
public static class Scenery
{
    private const int PatchTiles = 3;

    /// <summary>Khóa hình của thứ mọc trên ô này, null nếu trống.</summary>
    public static string? At(VillageMap map, IReadOnlyList<CanhVat> kinds, Tile t)
    {
        string ground = map.GroundAt(t).Id;
        // Chỗ từng có cây cũng để trống, kẻo vừa chặt xong thì mọc ra bụi cỏ khác.
        if (map.OriginalResourceAt(t) != null || map.BuildingOn(t) != null || map.RuinOn(t) != null) return null;
        for (int i = 0; i < kinds.Count; i++)
        {
            CanhVat kind = kinds[i];
            if (!Scatter.Hits(t, 2 * i + 10, kind.Phan) || !kind.Nen.Contains(ground)) continue;
            if (kind.Cum < 1 && !Scatter.Hits(new Tile(t.X / PatchTiles, t.Y / PatchTiles), 2 * i + 11, kind.Cum)) continue;
            if (!kind.GanNuoc || Paths.Neighbors(t).Any(n => map.Contains(n) && map.GroundAt(n).Cau)) return $"canh.{kind.Id}";
        }
        return null;
    }
}
