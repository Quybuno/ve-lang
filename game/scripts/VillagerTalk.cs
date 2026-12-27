using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Người đã thân thì chào khi người chơi lại gần, mỗi ngày một lần. Dân làng ngồi gần nhau thì lần lượt mỗi người nói một câu, xen giữa là lúc im lặng. Chỉ để nhìn, không cần bấm gì.</summary>
public partial class VillagerTalk : Node2D
{
    private const float GreetingTiles = 3;
    private const double TalkSeconds = 4, SilentSeconds = 3;

    /// <summary>Dải trên cùng đã có giờ, ngày và việc trước mắt.</summary>
    private const int HudHeight = 104;

    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;
    private double _time;

    /// <summary>Mỗi người chào lần gần nhất vào ngày nào, lúc nào.</summary>
    private readonly Dictionary<string, (int Day, double Time)> _greeted = [];

    public void Setup(DisplayData display, ISimulation sim, StandingView standing)
    {
        (_display, _sim, _standing) = (display, sim, standing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    /// <summary>Gọi sau mỗi bước của lõi. Giờ dừng thì chuyện cũng dừng.</summary>
    public void OnStepped(double seconds)
    {
        _time += seconds;
        foreach (TrangThaiDanLang v in _sim!.Region.DanLang)
            if (_sim.Visiting == null && _greeted.GetValueOrDefault(v.Loai).Day != _sim.State.Ngay && IsNear(v) && v.O == v.OToi && !_sim.IsHome(v) && _sim.FriendshipWith(v.Loai) > 0) _greeted[v.Loai] = (_sim.State.Ngay, _time);
        QueueRedraw();
    }

    private bool IsNear(TrangThaiDanLang v) => new Vector2((float)_sim!.State.NguoiChoi.X - v.O.X - 0.5f, (float)_sim.State.NguoiChoi.Y - v.O.Y - 0.5f).Length() <= GreetingTiles;

    public override void _Draw()
    {
        if (_sim == null) return;
        TrangThaiDanLang[] greeting = [.. _sim.Region.DanLang.Where(v => _greeted.TryGetValue(v.Loai, out (int Day, double Time) last) && last.Day == _sim.State.Ngay && _time - last.Time < SilentSeconds && v.O == v.OToi && !_sim.IsHome(v))];
        foreach (TrangThaiDanLang v in greeting) Say(v, _display.Chu[$"chao.{v.Loai}"]);
        if (greeting.Length > 0 || _time % (TalkSeconds + SilentSeconds) > TalkSeconds) return;
        TrangThaiDanLang[] talking = [.. _sim.Region.DanLang.Where(v => _sim.PoseOf(v) is { Kind: RuleIds.TanGau or RuleIds.SangChoi })];
        // Đang ở nhà tiếp khách thì chỉ nghe khách nói, không chờ tới lượt sau cả quán nước.
        if (talking.Where(v => IsNear(v) && _sim.PoseOf(v)!.Value.Kind == RuleIds.SangChoi).ToArray() is { Length: > 0 } guests) talking = guests;
        if (talking.Length == 0) return;
        int turn = (int)(_time / (TalkSeconds + SilentSeconds));
        TrangThaiDanLang speaker = talking[turn % talking.Length];
        // Ngày hội thì ai cũng nói về hội.
        string topic = _sim.IsCelebrating(speaker) ? $"reo.{_sim.Festival!.Def.Id}" : $"{_sim.PoseOf(speaker)!.Value.Kind}.{speaker.Loai}";
        string[] lines = _display.Chu[topic].Split('|');
        Say(speaker, lines[turn / talking.Length % lines.Length]);
    }

    private void Say(TrangThaiDanLang speaker, string text)
    {
        Rect2 place = SpeechBubble.PlaceOf(_font, text, GetViewport().GetCanvasTransform() * _standing.HeadOf(speaker));
        // Người đứng ngoài màn hình thì không nghe thấy.
        if (place.Position.Y >= HudHeight && GetViewportRect().Encloses(place)) SpeechBubble.Draw(this, _font, text, place);
    }
}
