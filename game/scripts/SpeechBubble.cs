using System.Collections.Generic;
using System.Linq;
using Godot;

namespace VeLang.Game;

/// <summary>Khung giấy có một câu, vẽ theo điểm ảnh màn hình để chữ sắc nét.</summary>
public static class SpeechBubble
{
    private const int FontSize = 24, Padding = 8, LongestLine = 460;
    private static readonly Color Paper = new("#F5DFB0"), Edge = new("#96633A"), Ink = new("#4A2C1A"), Heading = new("#96633A");

    /// <param name="bottom">Điểm giữa, nơi khung đứng trên đó một chút.</param>
    public static Rect2 PlaceOf(Font font, string text, Vector2 bottom)
    {
        Vector2 words = font.GetStringSize(text, fontSize: FontSize);
        return new Rect2(new Vector2(bottom.X - words.X / 2 - Padding, bottom.Y - words.Y - 3 * Padding).Round(), words + new Vector2(2, 1) * Padding);
    }

    public static void Draw(CanvasItem canvas, Font font, string text, Rect2 place)
    {
        canvas.DrawRect(place, Paper);
        canvas.DrawRect(place, Edge, filled: false, width: 3);
        canvas.DrawString(font, place.Position + new Vector2(Padding, Padding / 2f + font.GetAscent(FontSize)), text, fontSize: FontSize, modulate: Ink);
    }

    /// <summary>Câu dài thì xuống dòng. Khung đứng trên đầu người nói, nhưng luôn nằm trọn trong <paramref name="within"/>.</summary>
    /// <param name="title">Dòng nhỏ ở trên cùng, null thì không có.</param>
    public static void DrawLong(CanvasItem canvas, Font font, string? title, string text, Vector2 bottom, Rect2 within)
    {
        List<(string Text, Color Color)> lines = [.. (title == null ? [] : (string[])[title]).Select(t => (t, Heading)), .. Wrap(font, text).Select(t => (t, Ink))];
        float height = font.GetHeight(FontSize);
        Vector2 size = new Vector2(lines.Max(l => font.GetStringSize(l.Text, fontSize: FontSize).X), lines.Count * height) + new Vector2(2, 1) * Padding;
        Rect2 place = new((new Vector2(bottom.X - size.X / 2, bottom.Y - size.Y - 2 * Padding)).Clamp(within.Position, within.End - size).Round(), size);
        canvas.DrawRect(place, Paper);
        canvas.DrawRect(place, Edge, filled: false, width: 3);
        for (int i = 0; i < lines.Count; i++)
            canvas.DrawString(font, place.Position + new Vector2(Padding, Padding / 2f + i * height + font.GetAscent(FontSize)), lines[i].Text, fontSize: FontSize, modulate: lines[i].Color);
    }

    private static IEnumerable<string> Wrap(Font font, string text)
    {
        string line = "";
        foreach (string word in text.Split(' '))
        {
            string longer = line == "" ? word : $"{line} {word}";
            if (line != "" && font.GetStringSize(longer, fontSize: FontSize).X > LongestLine)
            {
                yield return line;
                longer = word;
            }
            line = longer;
        }
        yield return line;
    }
}
