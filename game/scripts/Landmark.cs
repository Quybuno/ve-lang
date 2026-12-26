using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Một cụm ô nền chặn đường liền nhau, vẽ chung bằng hình đứng trên cạnh dưới của cụm: ba nhân ba ô cây đa là một cây,
/// một dải lũy tre là nhiều khóm tre giống nhau xếp cạnh nhau.
/// </summary>
/// <param name="Under">Loại nền lộ ra dưới gốc: nền đi được ở ngay cạnh cụm.</param>
public sealed record Landmark(string Id, IReadOnlyList<Tile> Tiles, string Under)
{
    public int Left => Tiles.Min(t => t.X);
    public int Right => Tiles.Max(t => t.X) + 1;
    public int Bottom => Tiles.Max(t => t.Y) + 1;

    /// <param name="stands">Loại nền này có hình đứng hay không.</param>
    public static IReadOnlyList<Landmark> Find(VillageMap map, Func<string, bool> stands)
    {
        List<Landmark> found = [];
        HashSet<Tile> seen = [];
        foreach (Tile start in new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0)))
        {
            ODat ground = map.GroundAt(start);
            if (ground.Di || seen.Contains(start) || !stands(ground.Id)) continue;
            List<Tile> tiles = [start];
            string? under = null;
            seen.Add(start);
            for (int i = 0; i < tiles.Count; i++)
            {
                foreach (Tile next in Around(tiles[i]).Where(map.Contains))
                {
                    if (map.GroundAt(next).Id == ground.Id)
                    {
                        if (seen.Add(next)) tiles.Add(next);
                    }
                    else if (map.GroundAt(next).Di) under ??= map.GroundAt(next).Id;
                }
            }
            found.Add(new Landmark(ground.Id, tiles, under ?? ground.Id));
        }
        return found;
    }

    private static Tile[] Around(Tile t) => [new(t.X - 1, t.Y), new(t.X + 1, t.Y), new(t.X, t.Y - 1), new(t.X, t.Y + 1)];
}
