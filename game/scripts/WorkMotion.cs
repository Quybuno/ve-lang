using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Một người đang làm việc ngay lúc này.</summary>
/// <param name="Action">Việc đang làm, cũng là tên hình công cụ trên tay.</param>
/// <param name="Lean">Cả người nhích bao nhiêu px so với chỗ đứng.</param>
/// <param name="Hit">Công cụ đang bổ xuống, không thì đang giơ lên.</param>
public readonly record struct Swing(string Action, Vector2 Lean, bool Hit);

/// <summary>
/// Cảm giác tay khi làm việc: người chơi bổ tới đúng lúc có tiếng, thứ đang bị chặt hay cắt rung lên, hàng thu được nảy từ chỗ làm
/// tới đống của nó. Chỉ là chuyện nhìn: lõi đã tính xong mọi thứ, ở đây không đổi gì.
/// </summary>
public sealed class WorkMotion(GameData data, SoundData sounds, ISimulation sim)
{
    private const int Reach = 2, DrawBack = 1, ShakePx = 1, ShakeSwap = 3, HopPx = 14;
    private const double ReachSeconds = 0.14, DrawBackSeconds = 0.16, ShakeSeconds = 0.2, HopSeconds = 0.32;

    private readonly Dictionary<int, int> _amounts = sim.Region.Dong.ToDictionary(d => d.Id, d => d.So);
    private readonly Dictionary<int, Hop> _hops = [];
    private VillageMap _map = sim.Map;
    private int _day = sim.State.Ngay, _steps;

    /// <summary>Một mẻ hàng đang nảy từ chỗ làm tới đống.</summary>
    /// <param name="Before">Đống có bao nhiêu trước mẻ này; hàng tới nơi thì đống mới cao lên.</param>
    private sealed record Hop(Tile From, int Before, int Start);

    /// <summary>Gọi sau mỗi bước của lõi, trước <see cref="OnEvents"/>.</summary>
    public void OnStepped()
    {
        _steps++;
        int length = Steps(HopSeconds);
        foreach (int id in _hops.Where(h => _steps - h.Value.Start >= length).Select(h => h.Key).ToArray()) _hops.Remove(id);
    }

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        // Vừa sang vùng khác hay sang ngày thì mọi đống đã nằm sẵn đó, không có gì để nảy.
        bool sameScene = _map == sim.Map && _day == sim.State.Ngay;
        if (!sameScene) _hops.Clear();
        List<int> changed = [];
        foreach (IGameEvent e in events)
        {
            IGameEvent what = e is CompanionDid did && did.RegionId == sim.Region.VungId ? did.What : e;
            if (what is PileChanged pile) changed.Add(pile.PileId);
            else if (what is ActionDone done)
            {
                // Việc nào làm ra hàng thì đống của hàng đó đổi ngay trước khi báo việc xong.
                foreach (int id in changed)
                {
                    int before = _amounts.GetValueOrDefault(id);
                    if (sameScene && sim.Region.Dong.FirstOrDefault(d => d.Id == id) is { } grown && grown.So > before && Reaches(done.Tile, grown.O))
                        _hops[id] = new Hop(done.Tile, before, _steps);
                }
                changed.Clear();
            }
        }
        (_map, _day) = (sim.Map, sim.State.Ngay);
        _amounts.Clear();
        foreach (TrangThaiDong d in sim.Region.Dong) _amounts[d.Id] = d.So;
    }

    /// <summary>Nhát đang làm dở của người chơi: bổ tới khi có tiếng, rồi ngả về lấy đà cho nhát sau. Null khi tay rảnh.</summary>
    public Swing? SwingOf(ViecDangLam? work, Huong facing)
    {
        if (work == null) return null;
        (int since, int until) = Beat(work);
        bool hit = since < Steps(ReachSeconds);
        return new Swing(work.Viec, Ahead(facing) * (hit ? Reach : until <= Steps(DrawBackSeconds) ? -DrawBack : 0), hit);
    }

    /// <summary>Phía trước mặt.</summary>
    public static Vector2 Ahead(Huong facing) => facing switch { Huong.Xuong => Vector2.Down, Huong.Len => Vector2.Up, Huong.Trai => Vector2.Left, _ => Vector2.Right };

    /// <summary>Cây, bụi cỏ hay cây trồng ở ô này lệch sang bên bao nhiêu px vì vừa bị chặt trúng.</summary>
    public Vector2 ShakeAt(Tile t)
    {
        if (sim.State.NguoiChoi.DangLam is not { } work || work.O != t || !Hits(work)) return Vector2.Zero;
        int since = Beat(work).Since;
        return since >= Steps(ShakeSeconds) ? Vector2.Zero : since / ShakeSwap % 2 == 0 ? Vector2.Right * ShakePx : Vector2.Left * ShakePx;
    }

    /// <summary>Lượng để vẽ của một đống: mẻ đang nảy thì chưa tính.</summary>
    public int ShownAmount(TrangThaiDong pile) => _hops.TryGetValue(pile.Id, out Hop? hop) ? Math.Min(hop.Before, pile.So) : pile.So;

    /// <summary>Các mẻ đang nảy trong vùng này: đống nào, và mẻ hàng đang cách chỗ đống nằm bao nhiêu px.</summary>
    public IEnumerable<(TrangThaiDong Pile, Vector2 Offset)> Flying(float part)
    {
        foreach (TrangThaiDong pile in sim.Region.Dong)
        {
            if (!_hops.TryGetValue(pile.Id, out Hop? hop)) continue;
            float gone = Mathf.Clamp((_steps - hop.Start + part) / Steps(HopSeconds), 0, 1);
            Vector2 way = new Vector2(hop.From.X - pile.O.X, hop.From.Y - pile.O.Y) * WorldView.TilePx * (1 - gone);
            yield return (pile, (way - new Vector2(0, 4 * HopPx * gone * (1 - gone))).Round());
        }
    }

    /// <summary>Tưới, gieo, nhặt, cất thì không có gì để rung.</summary>
    private bool Hits(ViecDangLam work) => work.Viec == RuleIds.Gat || sim.Map.ResourceAt(work.O)?.Viec == work.Viec;

    /// <summary>Đã mấy bước từ nhát vừa rồi, và còn mấy bước tới nhát sau. Nhịp là nhịp của tiếng, nên mắt và tai khớp nhau.</summary>
    private (int Since, int Until) Beat(ViecDangLam work)
    {
        int length = data.CanBang.StepsFor(work.Viec), every = sounds.StepsBetween(work.Viec, data.CanBang.BuocMoiGiay) ?? length;
        // Bước đầu của việc đã tính là một bước làm, nên nhát đầu rơi vào số 1.
        int since = Math.Max(0, work.BuocLam - 1) % every;
        // Nhát cuối cùng thì không lấy đà nữa.
        return (since, work.BuocLam - 1 - since + every >= length ? int.MaxValue : every - since);
    }

    /// <summary>Hàng chỉ gộp vào đống gần đó, nên đống ở xa hơn là do người khác vừa đặt xuống.</summary>
    private bool Reaches(Tile work, Tile pile) => Math.Max(Math.Abs(work.X - pile.X), Math.Abs(work.Y - pile.Y)) <= data.CanBang.BanKinhGopDong;

    private int Steps(double seconds) => Mathf.RoundToInt(seconds * data.CanBang.BuocMoiGiay);
}
