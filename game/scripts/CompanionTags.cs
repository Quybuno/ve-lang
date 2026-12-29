using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Tên trên đầu người chơi máy, một câu ngắn khi họ vừa định làm gì ở gần người chơi, món họ vừa cất bay lên khỏi đầu, và tên chủ trên
/// mỗi mảnh đất. Vẽ theo điểm ảnh màn hình chứ không
/// phóng theo bản đồ, để chữ luôn sắc nét. Chỗ đông thì người ở gần được hiện tên trước, tên nào đè lên tên khác thì bỏ.
/// </summary>
public partial class CompanionTags : Node2D
{
    private const int NameSize = 24, Gap = 4, Outline = 8, MostTalking = 3, HudHeight = 104;
    private const int WantedPx = 32;
    private const double TalkSeconds = 3.5, GainSeconds = 1.6;
    private const float GainRise = 60;

    /// <summary>Nghe được người cách chừng này ô.</summary>
    private const float HearingTiles = 8;

    private readonly Dictionary<string, (string Activity, Tile Goal)> _plans = [];
    private readonly Dictionary<string, (string Text, double Left)> _talking = [];
    private readonly List<(string Who, string Text, double Left)> _gains = [];
    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Pictures _pictures = null!;
    private PlayerView _player = null!;
    private Font _font = null!;
    private int _said;

    public void Setup(GameData data, DisplayData display, ISimulation sim, StandingView standing, PlayerView player, Pictures pictures)
    {
        _pictures = pictures;
        (_data, _display, _sim, _standing, _player) = (data, display, sim, standing, player);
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
            string[] lines = _display.Chu[$"ban_choi_noi.{(plan.Viec == RuleIds.NgoiChoi && b.IsHelping && StoresAreFull() ? "kho_day" : plan.Viec)}"].Split('|');
            _talking[b.Id] = (lines[_said++ % lines.Length], TalkSeconds);
        }
    }

    /// <summary>Kho làng gần như hết chỗ, nên người giúp làng không gom thêm được gì.</summary>
    private bool StoresAreFull() => _sim!.Region.CongTrinh.Where(c => c.Ton != null).ToArray() is { Length: > 0 } stores
        && stores.All(c => c.Ton!.Values.Sum() >= _sim.Upgraded(_data.CongTrinh[c.Loai].Kho!).SucChua * 0.95);

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        foreach (CompanionStored c in events.OfType<CompanionStored>()) _gains.Add((c.CompanionId, $"+{c.Amount} {_display.Item(c.ItemId)}", GainSeconds));
    }

    public override void _Process(double delta)
    {
        for (int i = _gains.Count - 1; i >= 0; i--)
        {
            if (_gains[i].Left > delta) _gains[i] = _gains[i] with { Left = _gains[i].Left - delta };
            else _gains.RemoveAt(i);
        }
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
        Color light = new("#FFF8E8"), dark = new("#2B1E15"), own = new("#FFD65A");
        Transform2D toScreen = GetViewport().GetCanvasTransform();
        // Dải trên cùng đã có giờ, ngày và việc trước mắt, nên không vẽ tên ở đó.
        List<Rect2> taken = [new(0, 0, GetViewportRect().Size.X, HudHeight)];
        // Tên của chính người chơi hiện trước và màu khác, để không lạc mình giữa đám đông.
        DrawName(_display.Chu["ban_choi_noi.ban"], toScreen * (_player.Position - new Vector2(0, _standing.PlayerHeight)), own, dark, taken);
        foreach (TrangThaiBanChoi b in Nearby().OrderBy(b => !_talking.ContainsKey(b.Id)).ThenBy(Away))
        {
            Vector2 head = toScreen * (_standing.PositionOf(b) - new Vector2(0, _standing.HeightOf(b)));
            if (DrawName(CompanionLook.Name(_display, _sim, b.Id), head, light, dark, taken) is not { } place) continue;
            if (b.Xin is { } wanted) DrawWanted(wanted.Mon, place);

            if (!_talking.TryGetValue(b.Id, out (string Text, double) talk)) continue;
            Rect2 bubble = SpeechBubble.PlaceOf(_font, talk.Text, new Vector2(head.X, place.Position.Y));
            if (taken.Any(t => t.Intersects(bubble))) continue;
            taken.Add(bubble);
            SpeechBubble.Draw(this, _font, talk.Text, bubble);
        }
        DrawOwners(toScreen, own, dark, taken);
        foreach (TrangThaiBanChoi b in Nearby())
            foreach ((_, string text, double left) in _gains.Where(g => g.Who == b.Id))
                DrawText(text, toScreen * (_standing.PositionOf(b) - new Vector2(0, _standing.HeightOf(b))) - new Vector2(0, NameSize + GainRise * (float)(1 - left / GainSeconds)), own, dark);
    }

    /// <summary>Có nhà thì tên ở ngay dưới cửa nhà, chưa có thì ở chỗ chất hàng.</summary>
    private void DrawOwners(Transform2D toScreen, Color light, Color dark, List<Rect2> taken)
    {
        if (!_data.HasBed(_data.BanDo[_sim!.Region.BanDo])) return;
        foreach (TrangThaiBanChoi b in _sim.State.BanChoi ?? [])
        {
            if (_data.BanChoi.PlotOf(b.Id) is not { } plot) continue;
            TrangThaiCongTrinh? house = _sim.Region.CongTrinh.FirstOrDefault(c => c.Id == b.Nha);
            Tile at = house == null ? plot.Kho : _data.CongTrinh[house.Loai].AccessAt(house.O);
            string text = _display.Text(house == null ? "ban_choi_noi.dat_cua" : "ban_choi_noi.nha_cua", ("ten", _display.Chu[CompanionLook.Key(b.Id)]));
            if (_sim.Familiarity(b.Id) == 0) text = _display.Chu[house == null ? "hang_xom.dat_chua_biet" : "hang_xom.nha_chua_biet"];
            DrawName(text, toScreen * (new Vector2(at.X + 0.5f, at.Y + 1.1f) * WorldView.TilePx), light, dark, taken);
        }
    }

    /// <summary>Món họ đang thiếu, nổi ngay trên tên.</summary>
    private void DrawWanted(string item, Rect2 name)
    {
        Rect2 place = new(name.GetCenter().X - WantedPx / 2f, name.Position.Y - WantedPx - Gap, WantedPx, WantedPx);
        DrawRect(place.Grow(Gap), new Color("#F5DFB0"));
        DrawRect(place.Grow(Gap), new Color("#96633A"), filled: false, width: 2);
        if (_pictures.Find($"mon.{item}") is not { } picture)
        {
            DrawRect(place, new Color(_display.MauTam[$"mon.{item}"]));
            return;
        }
        // Món có hình cho từng mức nhiều ít thì lấy hình đầy nhất.
        Rect2 source = Pictures.IsFlat(picture) ? new((Pictures.Columns(picture) - 1) * WorldView.TilePx, 0, WorldView.TilePx, WorldView.TilePx) : new(Vector2.Zero, picture.GetSize());
        DrawTextureRectRegion(picture, place, source);
    }

    /// <returns>Chỗ của tên trên màn hình, null nếu đè lên thứ khác nên không vẽ.</returns>
    private Rect2? DrawName(string name, Vector2 head, Color color, Color outline, List<Rect2> taken)
    {
        Vector2 size = _font.GetStringSize(name, fontSize: NameSize);
        Rect2 place = new(head.X - size.X / 2, head.Y - Gap - size.Y, size);
        if (taken.Any(t => t.Intersects(place))) return null;
        taken.Add(place);
        DrawText(name, head - new Vector2(0, Gap), color, outline);
        return place;
    }

    /// <param name="bottom">Điểm giữa cạnh dưới của chữ.</param>
    private void DrawText(string text, Vector2 bottom, Color color, Color outline)
    {
        Vector2 size = _font.GetStringSize(text, fontSize: NameSize);
        Vector2 baseline = (bottom - new Vector2(size.X / 2, size.Y - _font.GetAscent(NameSize))).Round();
        DrawStringOutline(_font, baseline, text, fontSize: NameSize, size: Outline, modulate: outline);
        DrawString(_font, baseline, text, fontSize: NameSize, modulate: color);
    }

    private IEnumerable<TrangThaiBanChoi> Nearby() => (_sim?.State.BanChoi ?? []).Where(b => b.Than.VungId == _sim!.Region.VungId);

    private float Away(TrangThaiBanChoi b) => _standing.PositionOf(b).DistanceTo(_player.Position);
}
