using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Thú rừng ở vùng săn. Lớp dưới (<c>ground</c>) là dấu chân và bẫy, người đi đè lên; lớp trên là con thú, dấu trên đầu,
/// cây cung, vòng ngắm và mũi tên. Thiếu hình nào thì vẽ bằng nét và ô màu.
/// </summary>
public partial class WildView : Node2D
{
    private const int TilePx = WorldView.TilePx, BowFrame = 24;
    private const float FleeTiles = 3, ArrowSeconds = 0.15f;
    private static readonly Color Ink = new("#2A1A12"), Mark = new("#FFD65A"), Faint = new("#FFF8E8");

    private readonly GameData _data;
    private readonly DisplayData _display;
    private readonly Pictures _pictures;
    private readonly ISimulation _sim;
    private readonly bool _ground;
    private (int Day, string Region) _tracksOf;
    private IReadOnlyList<VetChan> _tracks = [];
    private (Vector2 From, Vector2 To, long Step)? _arrow;
    private long _steps;

    public WildView(GameData data, DisplayData display, Pictures pictures, ISimulation sim, bool ground)
    {
        (_data, _display, _pictures, _sim, _ground) = (data, display, pictures, sim, ground);
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public void OnStepped() => _steps++;

    /// <summary>Vừa thả tên: cho thấy nó bay.</summary>
    public void Shoot(Tile at, bool hit)
    {
        Vector2 from = Feet() - new Vector2(0, 10), to = Center(at);
        _arrow = (from, hit ? to : to + (to - from).Normalized() * TilePx, _steps);
    }

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_data.BanDo[_sim.Region.BanDo].Thu.Count == 0 && _sim.Region.Bay.Count == 0) return;
        if (_ground) DrawGround();
        else DrawAir();
    }

    private void DrawGround()
    {
        if (_tracksOf != (_sim.State.Ngay, _sim.Region.VungId))
        {
            _tracksOf = (_sim.State.Ngay, _sim.Region.VungId);
            _tracks = _sim.Tracks();
        }
        foreach (VetChan trail in _tracks)
            foreach (Tile t in trail.O)
            {
                if (_pictures.Find($"vet.{trail.Loai}") is { } print) DrawTextureRect(print, WorldView.TileRect(t), tile: false);
                else
                {
                    Color dot = new(Tint("vet"), 0.8f);
                    foreach ((int x, int y) in new[] { (4, 5), (7, 4), (9, 11), (12, 10) }) DrawRect(new Rect2(t.X * TilePx + x, t.Y * TilePx + y, 2, 2), dot);
                }
            }
        foreach (TrangThaiBay trap in _sim.Region.Bay)
        {
            Rect2 place = WorldView.TileRect(trap.O);
            if (_pictures.Find("bay") is { } cage) DrawTextureRectRegion(cage, place, new Rect2(trap.Thu == null ? 0 : TilePx, 0, TilePx, TilePx));
            else
            {
                Rect2 box = place.Grow(-3);
                DrawRect(box, Tint("bay"), filled: trap.Thu != null);
                DrawRect(box, Ink, filled: false);
                for (float x = box.Position.X + 3; x < box.End.X; x += 3) DrawLine(new Vector2(x, box.Position.Y), new Vector2(x, box.End.Y), Ink, 1);
            }
        }
    }

    private void DrawAir()
    {
        foreach (TrangThaiThu animal in _sim.Region.ConThu)
            if (animal.IsOut) DrawAnimal(animal);
        DrawBow();
        if (_sim.Aim is { } aim)
        {
            Vector2 at = Center(aim.O);
            DrawArc(at, 7 + (float)aim.Rong * 14, 0, Mathf.Tau, 40, aim.Khit ? Mark : Faint, aim.Khit ? 2 : 1);
        }
        if (_arrow is { } shot)
        {
            float part = (_steps - shot.Step) / (ArrowSeconds * _data.CanBang.BuocMoiGiay);
            if (part >= 1) _arrow = null;
            else
            {
                Vector2 tip = shot.From.Lerp(shot.To, part), back = (shot.From - shot.To).Normalized();
                DrawLine(tip + back * 8, tip, Ink, 2);
                DrawLine(tip + back * 8, tip + back * 6, Faint, 2);
            }
        }
    }

    private void DrawAnimal(TrangThaiThu animal)
    {
        Vector2 foot = new((animal.O.X + 0.5f) * TilePx, (animal.O.Y + 1) * TilePx - 1);
        bool left = Feet().X < foot.X;   // quay lưng về phía người: nó chưa biết gì
        float alpha = 1;
        int frame = animal.Dang switch { DangThu.AN => 0, DangThu.CHAY => 2, _ => 1 };
        if (animal.Dang == DangThu.CHAY)
        {
            float gone = 1 - (float)animal.ConLai / _data.CanBang.BuocMoiGiay;
            Vector2 away = (foot - Feet()).Normalized();
            foot += away * gone * FleeTiles * TilePx + new Vector2(0, -Mathf.Abs(Mathf.Sin(gone * Mathf.Pi * 4)) * 3);
            left = away.X < 0;
            alpha = 1 - gone * gone;
        }
        else left = !left;
        if (_pictures.Find($"thu.{animal.Loai}") is { } picture)
        {
            // Hình quay mặt sang phải; quay trái thì lật quanh chân.
            DrawSetTransform(foot.Round(), 0, new Vector2(left ? -1 : 1, 1));
            DrawTextureRectRegion(picture, new Rect2(-TilePx / 2f, -TilePx, TilePx, TilePx), new Rect2(frame * TilePx, 0, TilePx, TilePx), new Color(1, 1, 1, alpha));
            DrawSetTransform(Vector2.Zero);
        }
        else
        {
            Color body = new(Tint($"thu.{animal.Loai}"), alpha);
            float side = left ? -1 : 1;
            DrawRect(new Rect2(foot + new Vector2(-5, -7), new Vector2(10, 7)), body);
            Vector2 head = foot + new Vector2(side * 6 - 2, frame == 0 ? -5 : -12);
            DrawRect(new Rect2(head, new Vector2(5, 5)), body);
            DrawRect(new Rect2(head, new Vector2(5, 5)), new Color(Ink, alpha), filled: false);
        }
        if (animal.Dang is DangThu.NGE or DangThu.NGO)
        {
            Vector2 mark = foot + new Vector2(-1, -25);
            Color tint = animal.Dang == DangThu.NGO ? Mark : Faint;
            DrawRect(new Rect2(mark + new Vector2(-1, -1), new Vector2(5, 11)), Ink);
            DrawRect(new Rect2(mark, new Vector2(3, 5)), tint);
            DrawRect(new Rect2(mark + new Vector2(0, 6), new Vector2(3, 3)), tint);
        }
    }

    /// <summary>Cây cung trong tay lúc đang ngắm, và một nhịp ngay sau khi buông.</summary>
    private void DrawBow()
    {
        bool drawn = _sim.State.NguoiChoi.Ngam != null;
        if (!drawn && _arrow == null) return;
        Huong facing = _sim.State.NguoiChoi.Huong;
        Vector2 hand = Feet() + new Vector2(0, -10) + WorkMotion.Ahead(facing) * 6;
        if (_pictures.Find("dang.giuong_cung") is { } picture)
        {
            Vector2 frame = new(BowFrame, BowFrame);
            DrawTextureRectRegion(picture, new Rect2((hand - frame / 2).Round(), frame), new Rect2(new Vector2(drawn ? 0 : 1, StandingView.RowOf(facing)) * frame, frame));
            return;
        }
        Vector2 ahead = WorkMotion.Ahead(facing), across = new(-ahead.Y, ahead.X);
        Color wood = new("#835330");
        Vector2 top = hand - across * 8, bottom = hand + across * 8, belly = hand + ahead * 4;
        DrawPolyline([top, belly - across * 4, belly + across * 4, bottom], wood, 2);
        if (drawn) DrawPolyline([top, hand - ahead * 4, bottom], Faint, 1);
        else DrawLine(top, bottom, Faint, 1);
    }

    private Vector2 Feet() => new((float)_sim.State.NguoiChoi.X * TilePx, ((float)_sim.State.NguoiChoi.Y + (float)_data.CanBang.NguoiChoi.HopChan.Height / 2) * TilePx);

    private static Vector2 Center(Tile t) => new((t.X + 0.5f) * TilePx, (t.Y + 0.5f) * TilePx);

    private Color Tint(string key) => new(_display.MauTam[key]);
}
