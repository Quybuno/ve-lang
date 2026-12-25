using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Ô màu của người chơi và hàng đang cầm trên đầu. Camera là nút con nên tự bám theo.</summary>
public partial class PlayerView : Node2D
{
    private const int SizePx = 10, HandPx = 6;

    private DisplayData _display = null!;
    private ISimulation? _sim;
    private float _feetPx;
    private Vector2 _previous, _current;

    /// <summary>Điểm ngay trên hàng đang cầm, tính theo màn hình.</summary>
    public Vector2 AboveHand => GetGlobalTransformWithCanvas() * new Vector2(0, _feetPx - SizePx - HandPx - 2);

    public void Setup(GameData data, DisplayData display, ISimulation sim)
    {
        (_display, _sim) = (display, sim);
        _feetPx = (float)(data.CanBang.NguoiChoi.HopChan.Height / 2 * WorldView.TilePx);
        OnMovedAway();
        QueueRedraw();
    }

    /// <summary>Gọi sau mỗi bước của lõi.</summary>
    public void OnStepped() => (_previous, _current) = (_current, StatePosition());

    /// <summary>Gọi khi lõi đặt người chơi sang chỗ khác, có thể ở vùng khác: hình tới thẳng nơi đó, không trượt.</summary>
    public void OnMovedAway()
    {
        _previous = _current = Position = StatePosition();
        var camera = GetNode<Camera2D>("Camera");
        camera.LimitLeft = camera.LimitTop = 0;
        camera.LimitRight = _sim!.Map.Cols * WorldView.TilePx;
        camera.LimitBottom = _sim.Map.Rows * WorldView.TilePx;
    }

    /// <summary>Màn hình có thể vẽ nhiều lần giữa hai bước, nên nội suy cho mượt.</summary>
    /// <param name="part">Đã qua mấy phần của bước hiện tại, từ 0 tới 1.</param>
    public void ShowAt(float part) => Position = _previous.Lerp(_current, part);

    public override void _Draw()
    {
        if (_sim == null) return;
        float top = _feetPx - SizePx;
        DrawRect(new Rect2(-SizePx / 2, top, SizePx, SizePx), new Color(_display.MauTam["nguoi_choi"]));
        if (_sim.State.NguoiChoi.Tay is { } hand)
            DrawRect(new Rect2(-HandPx / 2, top - HandPx - 1, HandPx, HandPx), new Color(_display.MauTam[$"mon.{hand.Mon}"]));
    }

    private Vector2 StatePosition() =>
        new((float)_sim!.State.NguoiChoi.X * WorldView.TilePx, (float)_sim.State.NguoiChoi.Y * WorldView.TilePx);
}
