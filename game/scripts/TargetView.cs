using Godot;
using VeLang.Core;

namespace VeLang.Game;

/// <summary>Viền sáng ở ô mà phím E sẽ tác động.</summary>
public partial class TargetView : Node2D
{
    // Viền của mục đang chọn, mục 6.5 của ART_UI_SPEC.md.
    private static readonly Color Border = new("#FFCF1F");

    private ISimulation? _sim;

    public void Setup(ISimulation sim) => _sim = sim;

    public override void _Process(double delta)
    {
        Hint? hint = _sim?.PeekInteract();
        Visible = hint != null;
        if (hint is { } h) Position = new Vector2(h.Tile.X, h.Tile.Y) * WorldView.TilePx;
    }

    public override void _Draw() =>
        DrawRect(new Rect2(0.5f, 0.5f, WorldView.TilePx - 1, WorldView.TilePx - 1), Border, filled: false, width: 1);
}
