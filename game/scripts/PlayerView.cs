using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Chỗ đứng của người chơi trên màn hình, nội suy giữa hai bước. Camera là nút con nên tự bám theo. Hình vẽ ở <see cref="StandingView"/>.</summary>
public partial class PlayerView : Node2D
{
    private ISimulation? _sim;
    private Camera2D _camera = null!;
    private Pictures _pictures = null!;
    private float _feetPx;
    private Vector2 _previous, _current;

    /// <summary>Điểm ngay trên hàng đang cầm, tính theo màn hình.</summary>
    public Vector2 AboveHand => GetGlobalTransformWithCanvas() * new Vector2(0, _feetPx - StandingView.HeightWithLoad(_pictures, _sim!.State.NguoiChoi.Tay?.Mon));

    /// <summary>Bước vừa rồi đi được mấy ô.</summary>
    public float Moved => _previous.DistanceTo(_current) / WorldView.TilePx;

    /// <summary>Bước vừa rồi có đi hay không.</summary>
    public bool Walking => _previous != _current;

    public void Setup(GameData data, Pictures pictures, ISimulation sim)
    {
        (_pictures, _sim, _feetPx) = (pictures, sim, StandingView.FeetPx(data));
        _camera = GetNode<Camera2D>("Camera");
        OnMovedAway();
    }

    /// <summary>Gọi sau mỗi bước của lõi.</summary>
    public void OnStepped() => (_previous, _current) = (_current, StatePosition());

    /// <summary>Gọi khi lõi đặt người chơi sang chỗ khác, có thể ở vùng khác: hình tới thẳng nơi đó, không trượt.</summary>
    public void OnMovedAway()
    {
        _previous = _current = StatePosition();
        Position = Snap(_current);
        _camera.LimitLeft = _camera.LimitTop = 0;
        _camera.LimitRight = _sim!.Map.Cols * WorldView.TilePx;
        _camera.LimitBottom = _sim.Map.Rows * WorldView.TilePx;
    }

    /// <summary>Màn hình có thể vẽ nhiều lần giữa hai bước, nên nội suy cho mượt.</summary>
    /// <param name="part">Đã qua mấy phần của bước hiện tại, từ 0 tới 1.</param>
    public void ShowAt(float part) => Position = Snap(_previous.Lerp(_current, part));

    /// <summary>Làm tròn về đúng điểm ảnh của màn hình, để mọi chấm của hình pixel to bằng nhau khi đang đi.</summary>
    public Vector2 Snap(Vector2 world) => (world * _camera.Zoom).Round() / _camera.Zoom;

    private Vector2 StatePosition() =>
        new((float)_sim!.State.NguoiChoi.X * WorldView.TilePx, (float)_sim.State.NguoiChoi.Y * WorldView.TilePx);
}
