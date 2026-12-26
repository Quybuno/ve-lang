using System.Collections.Generic;
using System.Linq;
using Godot;

namespace VeLang.Game;

/// <summary>
/// Màu cỏ và tán lá theo mùa, mục 4.1 của ART_UI_SPEC.md. Hình cây cỏ đều vẽ ở màu mùa xuân; sang mùa khác thì đổi từng bậc sang dải
/// của mùa đó, nên không phải vẽ lại hình nào.
/// </summary>
public static class SeasonColors
{
    private const string Drawn = "xuan";

    // Mỗi dải từ bậc 0 tối nhất tới bậc 5 sáng nhất: cỏ, rồi tán lá.
    private static readonly Dictionary<string, string[]> Ramps = new()
    {
        ["xuan"] = ["4F7631 6A903B 87AA46 9CBC50 B4CE64 D5E58C", "1C331C 2B4C22 3F6B28 5C8D2F 86B43B BEDB5E"],
        ["ha"] = ["3E7A3B 559243 6CA94A 83BB54 A4CF69 CDE794", "17331F 225026 31702C 4B9335 76B842 B2DD62"],
        ["thu"] = ["77782E 95933A B1AA46 C4BB55 D9CE70 EFE6A0", "2A3A20 46552A 6B7434 97943F C2B553 E6DA84"],
        ["dong"] = ["5F7350 788A5E 909E6C A3AE7C BAC395 DADFBE", "20352C 34503E 4E6B50 6E8A63 98AD80 C6D3A8"],
    };

    /// <summary>Màu trong hình thành màu của mùa này; rỗng khi đang đúng mùa đã vẽ.</summary>
    public static IReadOnlyDictionary<uint, Color> For(string season) =>
        season == Drawn ? new Dictionary<uint, Color>() : Steps(Drawn).Zip(Steps(season)).ToDictionary(p => p.First.ToRgba32(), p => p.Second);

    private static IEnumerable<Color> Steps(string season) => Ramps[season].SelectMany(ramp => ramp.Split(' ')).Select(hex => new Color(hex));
}
