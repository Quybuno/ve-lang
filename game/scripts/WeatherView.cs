using Godot;
using VeLang.Core;

namespace VeLang.Game;

/// <summary>Mưa phùn phủ cả màn hình trong ngày mưa, theo bảng lớp phủ ở mục 4.3 của ART_UI_SPEC.md.</summary>
public partial class WeatherView : Control
{
    private const int Drops = 220;
    private const float Fall = 900, Slant = -0.22f, Length = 26;

    private static readonly Color Drop = new("#F0FAF6", 0.45f), Haze = new("#E0ECE2", 0.14f);

    private ISimulation? _sim;
    private double _time;

    public void Setup(ISimulation sim) => _sim = sim;

    public override void _Process(double delta)
    {
        if (_sim == null) return;
        Visible = _sim.IsRaining;
        if (!Visible) return;
        _time += delta;
        QueueRedraw();
    }

    public override void _Draw()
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
