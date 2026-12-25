using System.Collections.Generic;
using System.Linq;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Ghép chữ lấy từ <c>data/chu</c>.</summary>
public static class Texts
{
    /// <summary>Lấy một câu và điền các chỗ trống như <c>{ten}</c>.</summary>
    public static string Text(this DisplayData display, string key, params (string Name, object Value)[] blanks) =>
        blanks.Aggregate(display.Chu[key], (text, b) => text.Replace($"{{{b.Name}}}", b.Value.ToString()));

    /// <summary>Ví dụ "60 gỗ, 40 rơm".</summary>
    public static string Goods(this DisplayData display, IReadOnlyDictionary<string, int> goods) =>
        string.Join(", ", goods.Select(g => $"{g.Value} {display.Chu[$"mon.{g.Key}"].ToLowerInvariant()}"));
}
