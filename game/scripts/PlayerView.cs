using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Ô màu của người chơi. Camera là nút con nên tự bám theo.</summary>
public partial class PlayerView : Node2D
{
    private const int SizePx = 10;

    private ISimulation _sim = null!;
    private Color _color;
    private float _feetPx;
    private Vector2 _previous, _current;

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        _sim = sim;
        _color = new Color(display.MauTam["nguoi_choi"]);
        _feetPx = (float)(data.CanBang.NguoiChoi.HopChan.Height / 2 * WorldView.TilePx);
        _previous = _current = Position = StatePosition();

        var camera = GetNode<Camera2D>("Camera");
        camera.LimitLeft = camera.LimitTop = 0;
        camera.LimitRight = sim.Map.Cols * WorldView.TilePx;
        camera.LimitBottom = sim.Map.Rows * WorldView.TilePx;
        QueueRedraw();
    }

    /// <summary>Gọi sau mỗi bước của lõi.</summary>
    public void OnStepped() => (_previous, _current) = (_current, StatePosition());

    /// <summary>Gọi khi lõi đặt người chơi sang chỗ khác, để hình không trượt tới đó.</summary>
    public void OnMovedAway() => _previous = _current = StatePosition();

    // Màn hình có thể vẽ nhiều lần giữa hai bước, nên nội suy cho mượt.
    public override void _Process(double delta) =>
        Position = _previous.Lerp(_current, (float)Engine.GetPhysicsInterpolationFraction());

    public override void _Draw() => DrawRect(new Rect2(-SizePx / 2, _feetPx - SizePx, SizePx, SizePx), _color);

    private Vector2 StatePosition() =>
        new((float)_sim.State.NguoiChoi.X * WorldView.TilePx, (float)_sim.State.NguoiChoi.Y * WorldView.TilePx);
}
