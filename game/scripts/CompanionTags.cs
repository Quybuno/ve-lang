using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Tên trên đầu người chơi máy, và một câu ngắn khi họ vừa định làm gì ở gần người chơi. Vẽ theo điểm ảnh màn hình chứ không
/// phóng theo bản đồ, để chữ luôn sắc nét. Chỗ đông thì người ở gần được hiện tên trước, tên nào đè lên tên khác thì bỏ.
/// </summary>
public partial class CompanionTags : Node2D
{
    private const int NameSize = 24, TalkSize = 24, Gap = 4, Outline = 8, Padding = 8, MostTalking = 3, HudHeight = 104;
    private const double TalkSeconds = 3.5;

    /// <summary>Nghe được người cách chừng này ô.</summary>
    private const float HearingTiles = 8;

    private readonly Dictionary<string, (string Activity, Tile Goal)> _plans = [];
    private readonly Dictionary<string, (string Text, double Left)> _talking = [];
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private PlayerView _player = null!;
    private Font _font = null!;
    private int _said;

    public void Setup(DisplayData display, ISimulation sim, StandingView standing, PlayerView player)
    {
        (_display, _sim, _standing, _player) = (display, sim, standing, player);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    /// <summary>Gọi sau mỗi bước của lõi: ai vừa nghĩ ra việc mới ở gần đây thì nói một câu.</summary>
    public void OnStepped()
    {
        foreach (TrangThaiBanChoi b in Nearby())
        {
            if (b.YDinh is not { } plan || _plans.GetValueOrDefault(b.Id) == (plan.Viec, plan.O)) continue;
            _plans[b.Id] = (plan.Viec, plan.O);
            if (_talking.Count >= MostTalking || Away(b) > HearingTiles * WorldView.TilePx) continue;
            string[] lines = _display.Chu[$"ban_choi_noi.{plan.Viec}"].Split('|');
            _talking[b.Id] = (lines[_said++ % lines.Length], TalkSeconds);
        }
    }

    public override void _Process(double delta)
    {
        foreach ((string id, (string text, double left)) in _talking.ToArray())
        {
            if (left > delta) _talking[id] = (text, left - delta);
            else _talking.Remove(id);
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_sim == null) return;
        Color paper = new("#F5DFB0"), edge = new("#96633A"), ink = new("#4A2C1A"), light = new("#FFF8E8"), dark = new("#2B1E15"), own = new("#FFD65A");
        Transform2D toScreen = GetViewport().GetCanvasTransform();
        // Dải trên cùng đã có giờ, ngày và việc trước mắt, nên không vẽ tên ở đó.
        List<Rect2> taken = [new(0, 0, GetViewportRect().Size.X, HudHeight)];
        // Tên của chính người chơi hiện trước và màu khác, để không lạc mình giữa đám đông.
        DrawName(_display.Chu["ban_choi_noi.ban"], toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight)), own, dark, taken);
        foreach (TrangThaiBanChoi b in Nearby().OrderBy(b => !_talking.ContainsKey(b.Id)).ThenBy(Away))
        {
            Vector2 head = toScreen * (_standing.PositionOf(b) - new Vector2(0, _standing.HeightOf(b)));
            if (DrawName(_display.Chu[CompanionLook.Key(b.Id)], head, light, dark, taken) is not { } place) continue;

            if (!_talking.TryGetValue(b.Id, out (string Text, double) talk)) continue;
            Vector2 words = _font.GetStringSize(talk.Text, fontSize: TalkSize);
            Rect2 bubble = new(new Vector2(head.X - words.X / 2 - Padding, place.Position.Y - words.Y - 3 * Padding).Round(), words + new Vector2(2, 1) * 2 * Padding / 2);
            if (taken.Any(t => t.Intersects(bubble))) continue;
            taken.Add(bubble);
            DrawRect(bubble, paper);
            DrawRect(bubble, edge, filled: false, width: 3);
            DrawString(_font, bubble.Position + new Vector2(Padding, Padding / 2f + _font.GetAscent(TalkSize)), talk.Text, fontSize: TalkSize, modulate: ink);
        }
    }

    /// <returns>Chỗ của tên trên màn hình, null nếu đè lên thứ khác nên không vẽ.</returns>
    private Rect2? DrawName(string name, Vector2 head, Color color, Color outline, List<Rect2> taken)
    {
        Vector2 size = _font.GetStringSize(name, fontSize: NameSize);
        Rect2 place = new(head.X - size.X / 2, head.Y - Gap - size.Y, size);
        if (taken.Any(t => t.Intersects(place))) return null;
        taken.Add(place);
        Vector2 baseline = (place.Position + new Vector2(0, _font.GetAscent(NameSize))).Round();
        DrawStringOutline(_font, baseline, name, fontSize: NameSize, size: Outline, modulate: outline);
        DrawString(_font, baseline, name, fontSize: NameSize, modulate: color);
        return place;
    }

    private IEnumerable<TrangThaiBanChoi> Nearby() => (_sim?.State.BanChoi ?? []).Where(b => b.Than.VungId == _sim!.Region.VungId);

    private float Away(TrangThaiBanChoi b) => _standing.PositionOf(b).DistanceTo(_player.Position);
}
