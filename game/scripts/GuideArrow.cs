using System;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Mũi tên nhún trên chỗ cần tới cho việc đầu tiên đang làm. Chỗ ấy ở ngoài màn hình thì mũi tên nằm ở mép và chỉ về phía đó. Hết các việc
/// đầu tiên thì không bao giờ hiện nữa. Vẽ theo điểm ảnh màn hình để luôn rõ nét.
/// </summary>
public partial class GuideArrow : Node2D
{
    private const double SecondsPerLook = 0.25;
    private const float Bounce = 8, Speed = 5, EdgeGap = 72, TopBar = 128, AboveTile = 14, HalfWidth = 18, Length = 26;
    private static readonly Color Gold = new("#FFD65A"), Dark = new("#2B1E15");

    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Func<bool> _isPlaying = () => true;
    private Tile? _goal;
    private double _time, _sinceLook = SecondsPerLook;

    public void Setup(ISimulation sim, StandingView standing, Func<bool> isPlaying) => (_sim, _standing, _isPlaying) = (sim, standing, isPlaying);

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        _time += delta;
        if ((_sinceLook += delta) >= SecondsPerLook) (_goal, _sinceLook) = (_sim.GuideTile, 0);   // tìm khắp bản đồ nên không làm mỗi khung hình
        Visible = _goal != null && _isPlaying();
        if (Visible) QueueRedraw();
    }

    public override void _Draw()
    {
        if (_goal is not { } goal) return;
        // Người thì chỉ ngay trên đầu, vì lúc ngồi hay đang đi họ không đứng giữa ô.
        Vector2 top = _sim!.Region.DanLang.FirstOrDefault(v => v.O == goal && !_sim.IsHome(v)) is { } person ? _standing.HeadOf(person) : new Vector2(goal.X + 0.5f, goal.Y) * WorldView.TilePx;
        Vector2 tip = GetViewport().GetCanvasTransform() * top - new Vector2(0, AboveTile);
        Rect2 seen = GetViewport().GetVisibleRect();
        Rect2 inside = new(seen.Position + new Vector2(EdgeGap, TopBar), seen.Size - new Vector2(2 * EdgeGap, TopBar + EdgeGap));
        bool isSeen = inside.HasPoint(tip);
        Vector2 at = isSeen ? tip : tip.Clamp(inside.Position, inside.End);
        float angle = isSeen ? 0 : (tip - at).Angle() - Mathf.Pi / 2;   // hình gốc chỉ xuống
        DrawSetTransform(at.Round(), angle);
        float lift = -Mathf.Abs(Mathf.Sin((float)_time * Speed)) * Bounce;
        Vector2[] shape = [new(0, lift), new(-HalfWidth, lift - Length), new(-HalfWidth / 3, lift - Length), new(-HalfWidth / 3, lift - Length * 1.7f),
            new(HalfWidth / 3, lift - Length * 1.7f), new(HalfWidth / 3, lift - Length), new(HalfWidth, lift - Length)];
        DrawPolyline([.. shape, shape[0], shape[1]], Dark, 10);
        DrawColoredPolygon(shape, Gold);
    }
}
