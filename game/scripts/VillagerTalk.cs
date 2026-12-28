using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Lời dân làng: người đã thân chào khi người chơi lại gần, mỗi ngày một lần; ngồi gần nhau thì lần lượt mỗi người nói một câu, xen giữa
/// là lúc im lặng; đang kể chuyện nối kỳ thì chỉ nghe người kể. Trên đầu thỉnh thoảng hiện hình nhỏ: khát, mệt, vui. Chỉ để nhìn, không cần bấm gì.
/// </summary>
public partial class VillagerTalk : Node2D
{
    private const float GreetingTiles = 3;
    private const double TalkSeconds = 4, SilentSeconds = 3;

    /// <summary>Hình nhỏ hiện chừng này giây rồi nghỉ, mỗi người lệch nhau một chút, để cả làng không nhấp nháy cùng lúc.</summary>
    private const double MoodSeconds = 4, MoodEverySeconds = 10, MoodShiftSeconds = 2.3;
    private const int MoodGap = 6;

    /// <summary>Xem có chuyện gì chờ kể không thì chừng này giây một lần là đủ.</summary>
    private const double LookSeconds = 0.5;

    /// <summary>Dải trên cùng đã có giờ, ngày và việc trước mắt.</summary>
    private const int HudHeight = 104, Gap = 6;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Pictures _pictures = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;
    private Action<string> _tell = null!;
    private double _time, _untilLook;
    private StoryNow? _waiting;

    /// <summary>Ngày đã báo là tối nay có chuyện.</summary>
    private int _toldDay;

    /// <summary>Mỗi người chào lần gần nhất vào ngày nào, lúc nào.</summary>
    private readonly Dictionary<string, (int Day, double Time)> _greeted = [];

    /// <param name="tell">Báo một tin ở trên màn hình.</param>
    public void Setup(GameData data, DisplayData display, Pictures pictures, ISimulation sim, StandingView standing, Action<string> tell)
    {
        (_data, _display, _pictures, _sim, _standing, _tell) = (data, display, pictures, sim, standing, tell);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gọi sau mỗi bước của lõi. Giờ dừng thì chuyện cũng dừng.</summary>
    public void OnStepped(double seconds)
    {
        _time += seconds;
        foreach (TrangThaiDanLang v in _sim!.Region.DanLang)
            if (_sim.Visiting == null && _greeted.GetValueOrDefault(v.Loai).Day != _sim.State.Ngay && IsNear(v) && v.O == v.OToi && !_sim.IsHome(v) && _sim.FriendshipWith(v.Loai) > 0) _greeted[v.Loai] = (_sim.State.Ngay, _time);
        if ((_untilLook -= seconds) <= 0)
        {
            _untilLook = LookSeconds;
            _waiting = _sim.WaitingStory;
            if (_waiting is { } story && _toldDay != _sim.State.Ngay)
            {
                _toldDay = _sim.State.Ngay;
                _tell(_display.Text("mach.moi", ("ten", _display.Chu[$"dan_lang.{story.Speaker}"]), ("mach", _display.Chu[$"mach.{story.ThreadId}"])));
            }
        }
        QueueRedraw();
    }

    private bool IsNear(TrangThaiDanLang v) => new Vector2((float)_sim!.State.NguoiChoi.X - v.O.X - 0.5f, (float)_sim.State.NguoiChoi.Y - v.O.Y - 0.5f).Length() <= GreetingTiles;

    public override void _Draw()
    {
        if (_sim == null) return;
        if (_sim.Story is { } story)
        {
            Tell(story);
            return;
        }
        foreach ((int i, TrangThaiDanLang v) in _sim.Region.DanLang.Index()) DrawMood(v, i);
        TrangThaiDanLang[] greeting = [.. _sim.Region.DanLang.Where(v => _greeted.TryGetValue(v.Loai, out (int Day, double Time) last) && last.Day == _sim.State.Ngay && _time - last.Time < SilentSeconds && v.O == v.OToi && !_sim.IsHome(v))];
        foreach (TrangThaiDanLang v in greeting) Say(v, _display.Chu[$"chao.{v.Loai}"]);
        // Có chuyện để kể thì người mở lời ngồi chờ, không nói bâng quơ nữa.
        if (_waiting is { } next && Find(next.Speaker) is { } teller) Say(teller, _display.Text("mach.cho", ("mach", _display.Chu[$"mach.{next.ThreadId}"])));
        else if (greeting.Length == 0 && _time % (TalkSeconds + SilentSeconds) <= TalkSeconds) Chat();
    }

    private void Chat()
    {
        TrangThaiDanLang[] talking = [.. _sim!.Region.DanLang.Where(v => _sim.PoseOf(v) is { Kind: RuleIds.TanGau or RuleIds.SangChoi } || _sim.IsSharedHarvest && _sim.PoseOf(v) is { Kind: RuleIds.Gat })];
        // Đang ở nhà tiếp khách thì chỉ nghe khách nói, không chờ tới lượt sau cả quán nước.
        if (talking.Where(v => IsNear(v) && _sim.PoseOf(v)!.Value.Kind == RuleIds.SangChoi).ToArray() is { Length: > 0 } guests) talking = guests;
        if (talking.Length == 0) return;
        int turn = (int)(_time / (TalkSeconds + SilentSeconds));
        TrangThaiDanLang speaker = talking[turn % talking.Length];
        // Ngày hội thì ai cũng nói về hội, đang gặt chung thì ai cũng nói về lúa.
        string topic = _sim.IsSharedHarvest ? RuleIds.GatChung : _sim.IsCelebrating(speaker) ? $"reo.{_sim.Festival!.Def.Id}" : $"{_sim.PoseOf(speaker)!.Value.Kind}.{speaker.Loai}";
        string[] lines = _display.Chu[topic].Split('|');
        Say(speaker, lines[(_sim.IsSharedHarvest ? turn : turn / talking.Length) % lines.Length]);
    }

    /// <summary>Câu đang kể, xuống dòng cho gọn, tên chuyện nằm trên câu đầu. Người kể ở sát mép màn hình thì khung dịch vào trong.</summary>
    private void Tell(StoryNow story)
    {
        if (Find(story.Speaker) is not { } speaker) return;
        string line = _display.Chu[$"mach.{story.ThreadId}.{story.Part}"].Split('|')[story.Line];
        string? title = story.Line == 0 ? $"{_display.Chu[$"mach.{story.ThreadId}"]}, {story.Part}/{_data.MachChuyen[story.ThreadId].Ky.Count}" : null;
        SpeechBubble.DrawLong(this, _font, title, line, ScreenPointOf(speaker), new Rect2(Gap, HudHeight, GetViewportRect().Size - new Vector2(2 * Gap, HudHeight + Gap)));
    }

    private void DrawMood(TrangThaiDanLang v, int index)
    {
        if ((_time + index * MoodShiftSeconds) % MoodEverySeconds > MoodSeconds || v.NoiChuyen != null || _sim!.MoodOf(v) is not { } mood || _pictures.Find($"tam_trang.{mood}") is not { } picture) return;
        Transform2D view = GetViewport().GetCanvasTransform();
        Vector2 size = picture.GetSize() * view.Scale, at = view * (_standing.PositionOf(v) - new Vector2(0, _standing.HeightOf(v)));
        DrawTextureRect(picture, new Rect2((at - new Vector2(size.X / 2, size.Y + MoodGap)).Round(), size), tile: false);
    }

    private TrangThaiDanLang? Find(string person) => _sim!.Region.DanLang.FirstOrDefault(v => v.Loai == person);

    private Vector2 ScreenPointOf(TrangThaiDanLang v) => GetViewport().GetCanvasTransform() * _standing.HeadOf(v);

    private void Say(TrangThaiDanLang speaker, string text)
    {
        Rect2 place = SpeechBubble.PlaceOf(_font, text, ScreenPointOf(speaker));
        // Người đứng ngoài màn hình thì không nghe thấy.
        if (place.Position.Y >= HudHeight && GetViewportRect().Encloses(place)) SpeechBubble.Draw(this, _font, text, place);
    }
}
