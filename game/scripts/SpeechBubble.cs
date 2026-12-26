using Godot;

namespace VeLang.Game;

/// <summary>Khung giấy có một câu ngắn, vẽ theo điểm ảnh màn hình để chữ sắc nét.</summary>
public static class SpeechBubble
{
    private const int FontSize = 24, Padding = 8;
    private static readonly Color Paper = new("#F5DFB0"), Edge = new("#96633A"), Ink = new("#4A2C1A");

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
}
