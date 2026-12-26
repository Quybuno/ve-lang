using Godot;

namespace VeLang.Game;

/// <summary>Bong bóng lời nói trên đầu một người. Vẽ theo điểm ảnh màn hình để chữ luôn sắc nét, màu ở mục 6.1 của ART_UI_SPEC.md.</summary>
public static class SpeechBubble
{
    private const int FontSize = 24, PaddingX = 8, PaddingY = 4, Border = 3;
    private static readonly Color Paper = new("#F5DFB0"), Edge = new("#96633A"), Ink = new("#4A2C1A");

    public static Font Font => ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;

    /// <param name="tip">Điểm giữa cạnh dưới của bong bóng.</param>
    public static Rect2 PlaceAbove(Vector2 tip, string text)
    {
        Vector2 size = Font.GetStringSize(text, fontSize: FontSize) + new Vector2(PaddingX, PaddingY) * 2;
        return new Rect2((tip - new Vector2(size.X / 2, size.Y)).Round(), size);
    }

    public static void Draw(CanvasItem on, Rect2 place, string text)
    {
        on.DrawRect(place, Paper);
        on.DrawRect(place, Edge, filled: false, width: Border);
        on.DrawString(Font, place.Position + new Vector2(PaddingX, PaddingY + Font.GetAscent(FontSize)), text, fontSize: FontSize, modulate: Ink);
    }
}
