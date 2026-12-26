using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Dân làng ngồi gần nhau thì lần lượt mỗi người nói một câu, xen giữa là lúc im lặng. Chỉ để nhìn, không cần bấm gì.</summary>
public partial class VillagerTalk : Node2D
{
    private const double TalkSeconds = 4, SilentSeconds = 3;

    /// <summary>Dải trên cùng đã có giờ, ngày và việc trước mắt.</summary>
    private const int HudHeight = 104;

    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;
    private double _time;

    public void Setup(DisplayData display, ISimulation sim, StandingView standing)
    {
        (_display, _sim, _standing) = (display, sim, standing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    /// <summary>Gọi sau mỗi bước của lõi. Giờ dừng thì chuyện cũng dừng.</summary>
    public void OnStepped(double seconds)
    {
        _time += seconds;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null || _time % (TalkSeconds + SilentSeconds) > TalkSeconds) return;
        TrangThaiDanLang[] talking = [.. _sim.Region.DanLang.Where(v => _sim.PoseOf(v) is { Kind: RuleIds.TanGau })];
        if (talking.Length == 0) return;
        int turn = (int)(_time / (TalkSeconds + SilentSeconds));
        TrangThaiDanLang speaker = talking[turn % talking.Length];
        string[] lines = _display.Chu[$"{RuleIds.TanGau}.{speaker.Loai}"].Split('|');
        string text = lines[turn / talking.Length % lines.Length];
        Rect2 place = SpeechBubble.PlaceOf(_font, text, GetViewport().GetCanvasTransform() * _standing.HeadOf(speaker));
        // Người đứng ngoài màn hình thì không nghe thấy.
        if (place.Position.Y >= HudHeight && GetViewportRect().Encloses(place)) SpeechBubble.Draw(this, _font, text, place);
    }
}
