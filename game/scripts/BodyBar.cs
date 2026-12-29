using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bát cơm vơi dần theo bụng và một thanh sức, nằm dưới ô giờ. Cố ý không có số nào: nhìn bát là biết sắp phải ăn. Có món ngon đang đỡ sức
/// thì hiện hình món đó ở cuối.
/// </summary>
public partial class BodyBar : Node2D
{
    private const string BowlKey = "bat_com";
    private const int Frames = 5, Zoom = 3, IconPx = 16 * Zoom, BarWidth = 116, BarHeight = 18;
    private const float LowStrength = 0.2f, BlinkSeconds = 0.6f;

    private static readonly Rect2 Panel = new(28, 114, 196, 64);
    private static readonly Color Dark = new("#2B1E15", 0.92f), Edge = new("#7A5534"), Groove = new("#4A2C1A"), Strong = new("#A6EC66"), Tired = new("#FFA488"), Chilled = new("#79B0C6"), Shine = new("#FFF8E8", 0.35f);

    private ISimulation _sim = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private double _time;

    public void Setup(DisplayData display, Pictures pictures, ISimulation sim)
    {
        (_display, _pictures, _sim) = (display, pictures, sim);
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public override void _Process(double delta)
    {
        if (!Visible) return;
        _time += delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim.Body is not { } body) return;
        Rect2 panel = body.Meal == null ? Panel : Panel.GrowSide(Side.Right, IconPx + 8);
        DrawRect(panel, Dark);
        DrawRect(panel.Grow(-1.5f), Edge, filled: false, width: 3);

        // Đang đói thì bát nhấp nháy chậm, để liếc qua là thấy.
        Vector2 at = panel.Position + new Vector2(8, 8);
        bool dim = body.Hungry && _time % (2 * BlinkSeconds) < BlinkSeconds;
        DrawPicture(BowlKey, at, Mathf.CeilToInt(body.Food * (Frames - 1)), dim ? new Color(1, 1, 1, 0.45f) : Colors.White);

        Rect2 bar = new(at + new Vector2(IconPx + 10, (IconPx - BarHeight) / 2), BarWidth, BarHeight);
        DrawRect(bar.Grow(3), Edge);
        DrawRect(bar, Groove);
        Rect2 left = new(bar.Position, Mathf.Round(BarWidth * (float)body.Strength), BarHeight);
        DrawRect(left, body.Strength < LowStrength ? Tired : body.Cold && !body.ByFire ? Chilled : Strong);
        DrawRect(new Rect2(left.Position, left.Size.X, 4), Shine);

        if (body.Meal is { } meal) DrawPicture($"mon_an.{meal}", new Vector2(Panel.End.X, at.Y), 0, Colors.White);
    }

    private void DrawPicture(string key, Vector2 at, int frame, Color tint)
    {
        Rect2 spot = new(at, IconPx, IconPx);
        if (_pictures.Find(key) is { } picture) DrawTextureRectRegion(picture, spot, new Rect2(frame * 16, 0, 16, 16), tint);
        else DrawRect(spot.Grow(-8), new Color(_display.MauTam[key]) * tint);
    }
}
