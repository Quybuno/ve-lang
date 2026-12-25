using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Viền sáng ở ô mà phím E sẽ tác động. Đang làm thì ô đó sáng dần từ dưới lên tới khi xong.</summary>
public partial class TargetView : Node2D
{
    // Viền của mục đang chọn, mục 6.5 của ART_UI_SPEC.md.
    private static readonly Color Border = new("#FFCF1F"), Fill = new(Border, 0.45f);

    private GameData _data = null!;
    private ISimulation? _sim;
    private float _progress;

    public void Setup(GameData data, ISimulation sim) => (_data, _sim) = (data, sim);

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        ViecDangLam? job = _sim.State.NguoiChoi.DangLam;
        Tile? target = job?.O ?? _sim.PeekInteract()?.Tile;
        Visible = target != null;
        if (target is { } t) Position = new Vector2(t.X, t.Y) * WorldView.TilePx;

        float progress = job == null ? 0 : (float)job.BuocLam / _data.CanBang.StepsFor(job.Viec);
        if (progress == _progress) return;
        _progress = progress;
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(0, (1 - _progress) * WorldView.TilePx, WorldView.TilePx, _progress * WorldView.TilePx), Fill);
        DrawRect(new Rect2(0.5f, 0.5f, WorldView.TilePx - 1, WorldView.TilePx - 1), Border, filled: false, width: 1);
    }
}
