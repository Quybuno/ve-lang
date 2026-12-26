using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Khi sang chơi làng bạn: câu chào trên đầu chủ làng lúc khách lại gần, còn đứng xa thì chỉ hiện tên. Hình chủ làng do <see cref="StandingView"/> vẽ.</summary>
public partial class HostView : Node2D
{
    private const float GreetingTiles = 4;
    private const int NameSize = 24, Outline = 8, Gap = 4;

    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;

    public void Setup(DisplayData display, ISimulation sim, StandingView standing)
    {
        (_display, _sim, _standing) = (display, sim, standing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim?.Visiting is not { } visit || visit.RegionId != _sim.Region.VungId) return;
        TrangThaiNguoiChoi me = _sim.State.NguoiChoi;
        Vector2 head = GetViewport().GetCanvasTransform() * _standing.HeadOfHost(visit);
        if (new Vector2((float)me.X - visit.Door.X - 0.5f, (float)me.Y - visit.Door.Y - 0.5f).Length() <= GreetingTiles)
        {
            string text = _display.Text("tham.chao", ("ten", _sim.State.NhanVat.Ten));
            SpeechBubble.Draw(this, _font, text, SpeechBubble.PlaceOf(_font, text, head));
            return;
        }
        Vector2 corner = (head + new Vector2(-_font.GetStringSize(visit.Host.Ten, fontSize: NameSize).X / 2, -Gap)).Round();
        DrawStringOutline(_font, corner, visit.Host.Ten, fontSize: NameSize, size: Outline, modulate: new Color("#2B1E15"));
        DrawString(_font, corner, visit.Host.Ten, fontSize: NameSize, modulate: new Color("#FFF8E8"));
    }
}
