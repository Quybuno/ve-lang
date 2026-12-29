using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Mấy dòng ở mép trái màn hình kể người chơi máy vừa làm ra được gì, việc cho làng thì sáng hơn việc nhà họ. Cũng cộng sổ xem hôm nay
/// mỗi người đã góp bao nhiêu, cho <see cref="CompanionBoard"/>.
/// </summary>
public partial class CompanionFeed : Node2D
{
    private const int FontSize = 24, LineHeight = 34, Left = 28, Top = 188, MostLines = 6, Outline = 8, Pad = 8;   // Top nằm dưới khung bát cơm (BodyBar)
    private const double Seconds = 9, FadeSeconds = 1.5;

    private sealed record Line(string Key, string Text, int Amount, bool ForVillage, double Left);

    private readonly List<Line> _lines = [];
    private readonly Dictionary<string, int> _today = [];
    private DisplayData _display = null!;
    private ISimulation _sim = null!;
    private Font _font = null!;

    public void Setup(DisplayData display, ISimulation sim) => (_display, _sim, _font) = (display, sim, ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont);

    /// <summary>Số món người này đã cất hôm nay.</summary>
    public int StoredToday(string id) => _today.GetValueOrDefault(id);

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        foreach (IGameEvent e in events)
        {
            switch (e)
            {
                case DayStarted: _today.Clear(); break;
                case CompanionStored c:
                    _today[c.CompanionId] = _today.GetValueOrDefault(c.CompanionId) + c.Amount;
                    Tell(c.ForVillage ? "nhat_ky.kho_lang" : "nhat_ky.kho_rieng", c.CompanionId, c.Amount, c.ForVillage, ("mon", _display.Item(c.ItemId)));
                    break;
                case CompanionTraded { Earned: > 0 } c: Tell("nhat_ky.ban_hang", c.CompanionId, c.Earned, c.ForVillage); break;
                case CompanionBuilt c: Tell("nhat_ky.dat_nha", c.CompanionId, 0, forVillage: false, ("nha", Building(c.DefId))); break;
                case CompanionFinished c: Tell("nhat_ky.xong_nha", c.CompanionId, 0, c.Owner == null, ("nha", Building(c.DefId))); break;
            }
        }
    }

    /// <summary>Cùng một người cất tiếp cùng một món thì cộng vào dòng cũ, để chỗ cho người khác.</summary>
    private void Tell(string text, string who, int amount, bool forVillage, params (string, object)[] more)
    {
        string key = $"{text} {who} {string.Join(" ", more.Select(m => m.Item2))}";
        int old = _lines.FindIndex(l => l.Key == key);
        if (old >= 0)
        {
            amount += _lines[old].Amount;
            _lines.RemoveAt(old);
        }
        _lines.Add(new Line(key, _display.Text(text, [("ten", CompanionLook.Name(_display, _sim, who)), ("so", amount), .. more]), amount, forVillage, Seconds));
        // Chật thì bỏ tin nhà người ta trước, tin của làng sau.
        if (_lines.Count > MostLines) _lines.Remove(_lines.Find(l => !l.ForVillage) ?? _lines[0]);
    }

    private string Building(string id) => _display.Chu[$"cong_trinh.{id}"].ToLowerInvariant();

    public override void _Process(double delta)
    {
        for (int i = _lines.Count - 1; i >= 0; i--)
        {
            _lines[i] = _lines[i] with { Left = _lines[i].Left - delta };
            if (_lines[i].Left <= 0) _lines.RemoveAt(i);
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach ((int i, Line line) in _lines.Index())
        {
            float alpha = (float)Mathf.Min(1, line.Left / FadeSeconds);
            Vector2 baseline = new(Left, Top + i * LineHeight + _font.GetAscent(FontSize));
            float width = _font.GetStringSize(line.Text, fontSize: FontSize).X;
            DrawRect(new Rect2(Left - Pad, Top + i * LineHeight, width + 2 * Pad, LineHeight), new Color("#2B1E15", 0.6f * alpha));
            DrawStringOutline(_font, baseline, line.Text, fontSize: FontSize, size: Outline, modulate: new Color("#2B1E15", alpha));
            DrawString(_font, baseline, line.Text, fontSize: FontSize, modulate: new Color(line.ForVillage ? "#FFD65A" : "#FFF8E8", alpha));
        }
    }
}
