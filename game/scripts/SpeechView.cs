using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Lời dân làng nói với nhau: câu chào ở cửa nhà mới, và câu xin, câu đưa khi người này sang giỏ của người kia lấy hàng.</summary>
public partial class SpeechView : Node2D
{
    private const int Gap = 6, NearTiles = 4;
    private const double LineSeconds = 2.5;

    private GameData _data = null!;
    private DisplayData _display = null!;
    private ISimulation? _sim;
    private StandingView _standing = null!;
    private Font _font = null!;
    private readonly List<(string Taker, string Owner, double Left)> _errands = [];

    public void Setup(GameData data, DisplayData display, ISimulation sim, StandingView standing)
    {
        (_data, _display, _sim, _standing) = (data, display, sim, standing);
        _font = ThemeDB.GetProjectTheme().DefaultFont ?? ThemeDB.FallbackFont;
    }

    /// <summary>Người sang tận giỏ thì mới có lời; người tới hạn mà không đi được thì lấy trong im lặng.</summary>
    public void OnErrand(BasketTaken taken)
    {
        if (_sim == null || Find(taken.TakerId) is not { } taker) return;
        if (_sim.Baskets.Any(b => b.VillagerId == taken.VillagerId && b.Tile == taker.O) && !_errands.Any(e => e.Taker == taken.TakerId))
            _errands.Add((taken.TakerId, taken.VillagerId, 2 * LineSeconds));
    }

    public override void _Process(double delta)
    {
        for (int i = _errands.Count - 1; i >= 0; i--)
            if (_errands[i].Left <= delta) _errands.RemoveAt(i);
            else _errands[i] = _errands[i] with { Left = _errands[i].Left - delta };
        QueueRedraw();
    }

    private TrangThaiDanLang? Find(string person) => _sim!.Region.DanLang.Concat(_sim.Campers).FirstOrDefault(v => v.Loai == person);

    public override void _Draw()
    {
        if (_sim == null) return;
        foreach ((string takerId, string ownerId, double left) in _errands)
        {
            if (Find(takerId) is not { } taker) continue;
            if (left > LineSeconds) Say(taker, _display.Chu[$"sang.{takerId}.xin"]);
            else if (Find(ownerId) is { } owner && Math.Abs(owner.O.X - taker.O.X) + Math.Abs(owner.O.Y - taker.O.Y) <= NearTiles) Say(owner, _display.Chu[$"sang.{ownerId}.cho"]);
        }
        TrangThaiDanLang[] talking = [.. _sim.Region.DanLang.Where(v => v.NoiChuyen != null)];
        if (talking.FirstOrDefault(v => v.MoiVe) is not { } guest || talking.FirstOrDefault(v => !v.MoiVe) is not { } host) return;
        bool hostSpeaks = guest.NoiChuyen > _data.CanBang.GreetingSteps / 2;
        TrangThaiDanLang speaker = hostSpeaks ? host : guest;
        Say(speaker, _display.Chu[$"{(hostSpeaks ? "don" : "dap")}.{guest.Loai}"]);
    }

    private void Say(TrangThaiDanLang speaker, string text)
    {
        Vector2 head = GetViewport().GetCanvasTransform() * (_standing.PositionOf(speaker) - new Vector2(0, _standing.HeightOf(speaker)));
        Rect2 screen = GetViewportRect();
        if (!screen.HasPoint(head)) return;
        Rect2 place = SpeechBubble.PlaceOf(_font, text, head);
        place.Position = new Vector2(Mathf.Clamp(place.Position.X, Gap, screen.Size.X - place.Size.X - Gap), place.Position.Y);
        SpeechBubble.Draw(this, _font, text, place);
    }
}
