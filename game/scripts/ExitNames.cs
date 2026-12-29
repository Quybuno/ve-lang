using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Tên vùng bên kia treo ngay ở lối đi, hiện dần khi người chơi lại gần, để biết đây là lối sang đâu. Mũi tên chỉ ra ngoài mép bản đồ.
/// Vẽ theo điểm ảnh màn hình để chữ sắc nét.
/// </summary>
public partial class ExitNames : Node2D
{
    private const int FontSize = 30, Outline = 10, ArrowSize = 9, Gap = 14;

    /// <summary>Cách lối đi chừng này ô thì bắt đầu hiện, gần hơn <see cref="FullTiles"/> thì rõ hẳn.</summary>
    private const float ShowTiles = 7, FullTiles = 5;

    /// <summary>Lề của màn hình; trên cùng chừa chỗ cho giờ, ngày và việc trước mắt.</summary>
    private const float Edge = 24, TopEdge = 120;

    /// <summary>Nửa bề ngang và bề cao của người chơi trên màn hình, kèm một khoảng hở.</summary>
    private const float PlayerHalfWidth = 40, PlayerHeight = 96;

    private static readonly Color Words = new("#FFD65A"), Dark = new("#2B1E15");

    private DisplayData _display = null!;
    private ISimulation? _sim;
    private PlayerView _player = null!;
    private Font _font = null!;

    public void Setup(DisplayData display, ISimulation sim, PlayerView player) =>
        (_display, _sim, _player, _font) = (display, sim, player, ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont);

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim == null) return;
        Vector2 me = new((float)_sim.State.NguoiChoi.X, (float)_sim.State.NguoiChoi.Y);
        // Lối rộng hai ô thì chỉ một tên, ở giữa.
        foreach (IGrouping<string, (Tile Tile, string RegionId)> way in _sim.Exits.GroupBy(e => e.RegionId))
        {
            List<Vector2> centers = [.. way.Select(e => new Vector2(e.Tile.X + 0.5f, e.Tile.Y + 0.5f))];
            Vector2 center = centers.Aggregate(Vector2.Zero, (sum, c) => sum + c) / centers.Count;
            float alpha = Mathf.Clamp((ShowTiles - centers.Min(me.DistanceTo)) / (ShowTiles - FullTiles), 0, 1);
            if (alpha > 0) Label(_display.Chu[$"vung.{way.Key}"], center, Outward(way.First().Tile), alpha);
        }
    }

    /// <summary>Lối ở mép nào thì mũi tên chỉ ra phía đó; cửa nằm giữa bản đồ thì chỉ xuống cửa.</summary>
    private Vector2 Outward(Tile t) =>
        t.X == 0 ? Vector2.Left : t.X == _sim!.Map.Cols - 1 ? Vector2.Right : t.Y == 0 ? Vector2.Up : Vector2.Down;

    private void Label(string name, Vector2 tile, Vector2 outward, float alpha)
    {
        Transform2D toScreen = GetViewport().GetCanvasTransform();
        Vector2 exit = toScreen * (tile * WorldView.TilePx);
        Vector2 size = new(_font.GetStringSize(name, fontSize: FontSize).X, _font.GetHeight(FontSize) + ArrowSize + Gap);
        Vector2 screen = GetViewportRect().Size;
        Rect2 place = new(new Vector2(exit.X - size.X / 2, exit.Y - size.Y - WorldView.TilePx), size);
        place.Position = place.Position.Clamp(new Vector2(Edge, TopEdge), screen - size - new Vector2(Edge, Edge));

        Vector2 player = _player.GetGlobalTransformWithCanvas().Origin;
        Rect2 body = new(player.X - PlayerHalfWidth, player.Y - PlayerHeight, 2 * PlayerHalfWidth, PlayerHeight);
        if (place.Intersects(body))
            place.Position = new Vector2(body.End.X + size.X + Edge < screen.X ? body.End.X + Gap : body.Position.X - size.X - Gap, place.Position.Y);
        place.Position = place.Position.Round();

        Vector2 baseline = place.Position + new Vector2(0, _font.GetAscent(FontSize));
        DrawStringOutline(_font, baseline, name, fontSize: FontSize, size: Outline, modulate: new Color(Dark, alpha));
        DrawString(_font, baseline, name, fontSize: FontSize, modulate: new Color(Words, alpha));

        Vector2 at = place.Position + new Vector2(size.X / 2, _font.GetHeight(FontSize) + Gap / 2f);
        Vector2 across = outward.Orthogonal() * ArrowSize;
        Vector2[] arrow = [at + outward * ArrowSize, at - outward * ArrowSize / 2 + across, at - outward * ArrowSize / 2 - across];
        DrawPolyline([.. arrow, arrow[0], arrow[1]], new Color(Dark, alpha), width: 5);
        DrawColoredPolygon(arrow, new Color(Words, alpha));
    }
}
