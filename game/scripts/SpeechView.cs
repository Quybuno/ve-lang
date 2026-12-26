using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Lời dân làng nói với nhau. Bây giờ chỉ có câu chào ở cửa nhà mới: người ra đón nói trước, hộ mới đáp lại.</summary>
public partial class SpeechView : Node2D
{
    private const int Gap = 6;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;

    public void Setup(GameData data, DisplayData display, ISimulation sim, StandingView standing)
    {
        (_data, _display, _sim, _standing) = (data, display, sim, standing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim == null) return;
        TrangThaiDanLang[] talking = [.. _sim.Region.DanLang.Where(v => v.NoiChuyen != null)];
        if (talking.FirstOrDefault(v => v.MoiVe) is not { } guest || talking.FirstOrDefault(v => !v.MoiVe) is not { } host) return;
        bool hostSpeaks = guest.NoiChuyen > _data.CanBang.GreetingSteps / 2;
        TrangThaiDanLang speaker = hostSpeaks ? host : guest;
        string text = _display.Chu[$"{(hostSpeaks ? "don" : "dap")}.{guest.Loai}"];

        Vector2 head = GetViewport().GetCanvasTransform() * (_standing.PositionOf(speaker) - new Vector2(0, _standing.HeightOf(speaker)));
        Rect2 screen = GetViewportRect();
        if (!screen.HasPoint(head)) return;
        Rect2 place = SpeechBubble.PlaceOf(_font, text, head);
        place.Position = new Vector2(Mathf.Clamp(place.Position.X, Gap, screen.Size.X - place.Size.X - Gap), place.Position.Y);
        SpeechBubble.Draw(this, _font, text, place);
    }
}
