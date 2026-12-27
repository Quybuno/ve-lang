using System;
using Godot;
using VeLang.Core;

namespace VeLang.Game;

/// <summary>Mưa phùn phủ cả màn hình trong ngày mưa, lá rơi trong ngày thu tạnh ráo, theo bảng lớp phủ ở mục 4.3 của ART_UI_SPEC.md.</summary>
public partial class WeatherView : Control
{
    private const int Drops = 220;
    private const float Fall = 900, Slant = -0.22f, Length = 26;

    private static readonly Color Drop = new("#F0FAF6", 0.45f), Haze = new("#E0ECE2", 0.14f);

    private const string LeafSeason = "thu";
    private const int Leaves = 16;
    private const float LeafFall = 55, LeafDrift = -30, LeafSway = 34, LeafMargin = 40, LeafPixel = 3;

    private static readonly Color[] LeafColors = [new("#E0A23A"), new("#D9742F"), new("#EFC457")];

    private ISimulation? _sim;
    private double _time;

    public void Setup(ISimulation sim) => _sim = sim;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        Visible = _sim.IsRaining || _sim.Season == LeafSeason;
        if (!Visible) return;
        _time += delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim!.IsRaining) DrawRain();
        else DrawLeaves();
    }

    /// <summary>Lá chao qua chao lại, lúc ngang lúc dọc, thưa thôi để không rối mắt.</summary>
    private void DrawLeaves()
    {
        Vector2 room = Size + new Vector2(2, 2) * LeafMargin;
        for (int i = 0; i < Leaves; i++)
        {
            float place = i * 0.61803f % 1, speed = 0.75f + i * 0.37f % 0.5f;
            double turn = _time * (0.9 + speed) + i;
            double x = place * room.X + _time * LeafDrift * speed + Math.Sin(turn) * LeafSway, y = i * 137.5 + _time * LeafFall * speed;
            Vector2 at = new Vector2(Mathf.PosMod((float)x, room.X), Mathf.PosMod((float)y, room.Y)) - new Vector2(LeafMargin, LeafMargin);
            bool flat = Math.Cos(turn) > 0;
            DrawRect(new Rect2(at.Snapped(LeafPixel), (flat ? new Vector2(3, 2) : new Vector2(2, 3)) * LeafPixel), LeafColors[i % LeafColors.Length]);
        }
    }

    private void DrawRain()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), Haze);
        float height = Size.Y + Length, width = Size.X - height * Slant;
        for (int i = 0; i < Drops; i++)
        {
            // Mỗi giọt một chỗ và một tốc độ cố định, suy từ số thứ tự.
            float place = i * 0.61803f % 1, speed = 0.8f + i * 0.37f % 0.4f;
            float y = (float)((i * 137.5 + _time * Fall * speed) % height);
            Vector2 at = new(place * width + y * Slant, y - Length);
            DrawLine(at, at + new Vector2(Slant, 1) * Length, Drop, 2);
        }
    }
}
