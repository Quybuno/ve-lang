using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một bóng cá trong nước. Nhìn chỉ biết cỡ; loài nào thì câu lên mới biết.</summary>
/// <param name="Size">0 nhỏ, 1 vừa, 2 to, 3 là cá bí mật; con đầu đàn đã tính to hơn một cỡ.</param>
public sealed record FishShadow(Tile Tile, int Size, bool Leader, string ItemId, int Key);

/// <summary>Cuộc giằng co đang diễn ra, cho phần hình.</summary>
/// <param name="Needed">Số nhịp phải đủ.</param>
/// <param name="Bubbling">Cá to đang sủi bọt: bấm lúc này.</param>
/// <param name="Red">Dây đỏ: bấm nữa lúc này là sổng.</param>
public readonly record struct FishFight(Tile Tile, int Size, int Beats, int Needed, bool Bubbling, bool Red);

/// <summary>
/// Câu cá, luật ở <c>docs/CAU_CA.md</c>. Người chơi quăng theo bóng cá, giật, rồi kéo con vừa và con to; người chơi máy
/// thì thả, chờ, giật là được.
/// </summary>
internal sealed class FishingSystem(
    GameData data, GameState game, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, MovementSystem movement, StorageSystem storage, CalendarSystem calendar, List<IGameEvent> events, bool keepsBook)
{
    private IReadOnlyList<Tile>? _reachable;
    private string? _reachableSeason;
    private IReadOnlyList<FishShadow> _shadows = [];
    private (int Day, int Minute, int Taken, string Rod, bool Rain) _shadowsAt;

    /// <summary>Khóa bóng cá: bóng thường là lượt × 100 + thứ tự, cá bí mật là mốc này cộng giờ.</summary>
    private const int LegendKey = 1_000_000, LegendCaught = 2_000_000;

    private ChiSoBongCa? ShadowRules => keepsBook ? data.CanBang.CauCa.Bong : null;

    public bool IsWater(Tile t) => map.Contains(t) && map.GroundAt(t).Cau;

    /// <summary>Thả câu được, chưa xét có cần câu hay không.</summary>
    public bool CanCast(Tile t) => IsWater(t) && !HandIsInTheWay && (Biting(t).Any() || Target() != null);

    /// <summary>Tay đang ôm thứ không phải cá, hoặc đã đầy cá.</summary>
    public bool HandIsInTheWay => player.Tay is { } hand && !(data.IsFish(hand.Mon) && storage.RoomInHand(hand.Mon) > 0);

    public bool IsReeling => player.CauCa is { Keo: true };

    /// <summary>Cần đang dùng: cây tốt nhất còn lành; hỏng hết thì cây thường nhất.</summary>
    public CanCau Rod => RodInHand?.Cau ?? data.CongCu.Values.Select(c => c.Cau).FirstOrDefault(c => c != null) ?? new CanCau(1, data.CanBang.CauCa.GiayCan, 0);

    private CongCu? RodInHand
    {
        get
        {
            CongCu? best = null, plain = null;
            foreach (CongCu c in data.CongCu.Values)
            {
                if (c.Cau == null || !game.CongCuList.Contains(c.Id)) continue;
                if (plain == null || c.Cau.Tam < plain.Cau!.Tam) plain = c;
                if (!IsBroken(c) && (best == null || c.Cau.Tam > best.Cau!.Tam)) best = c;
            }
            return best ?? plain;
        }
    }

    private bool IsBroken(CongCu rod) => keepsBook && rod.Cau!.Ben > 0 && RodSystem.WearOf(game, rod.Id) >= rod.Cau.Ben;

    private bool Broken => RodInHand is { } rod && IsBroken(rod);

    /// <summary>Phao sẽ rơi ở đâu nếu thả câu lúc này: cạnh bóng gần nhất trước mặt, null nếu không có bóng nào trong tầm.</summary>
    public FishShadow? Target()
    {
        if (ShadowRules is not { } rules) return null;
        Tile at = movement.StandingTile(), faced = movement.FacedTile();
        (int dx, int dy) = (faced.X - at.X, faced.Y - at.Y);
        IReadOnlyList<FishShadow> shadows = Shadows();
        foreach (FishShadow legend in shadows)
            if (legend.Key >= LegendKey && InCast(legend.Tile, at, dx, dy, rules)) return legend;
        for (int ahead = 1; ahead <= Rod.Tam; ahead++)
            for (int side = 0; side <= rules.TamNgang * 2; side++)
            {
                int aside = (side + 1) / 2 * (side % 2 == 0 ? 1 : -1);   // 0, -1, 1, -2, 2...
                Tile t = new(at.X + dx * ahead - dy * aside, at.Y + dy * ahead + dx * aside);
                foreach (FishShadow s in shadows)
                    if (s.Tile == t) return s;
            }
        return null;
    }

    private bool InCast(Tile t, Tile at, int dx, int dy, ChiSoBongCa rules)
    {
        int ahead = (t.X - at.X) * dx + (t.Y - at.Y) * dy, aside = (t.Y - at.Y) * dx - (t.X - at.X) * dy;
        return ahead >= 1 && ahead <= Rod.Tam && Math.Abs(aside) <= rules.TamNgang;
    }

    /// <summary>Những bóng cá đang có ở vùng này. Suy từ ngày, giờ, vùng nên không phải lưu.</summary>
    public IReadOnlyList<FishShadow> Shadows()
    {
        if (ShadowRules is not { } rules) return [];
        int minute = game.BuocTrongNgay / data.CanBang.BuocMoiPhutGame;
        string rod = $"{Rod.Tam}/{Rod.DauDan}";
        var key = (game.Ngay, minute, state.BongMatList.Count, rod, calendar.IsRaining);
        if (key == _shadowsAt) return _shadows;
        _shadowsAt = key;
        IReadOnlyList<Tile> water = Reachable();
        int count = water.Count == 0 ? 0 : Math.Clamp(water.Count / rules.OMoiBong, rules.ItNhat, 99);
        int stay = rules.GioOLai * 60, region = Dice.NumberOf(state.VungId);
        List<FishShadow> found = [];
        for (int i = 0; i < count; i++)
        {
            // Mỗi bóng đổi lệch nhau một chút, để không cả đàn biến mất cùng lúc.
            int offset = i * stay / count, turn = (minute + offset) / stay, id = turn * 100 + i;
            if (state.BongMatList.Contains(id)) continue;
            double Roll(int what) => Dice.Roll(game.Ngay, region, id, what);
            Tile t = water[(int)(Roll(1) * water.Count)];
            if (found.Exists(s => s.Tile == t)) continue;
            int born = Math.Max(0, turn * stay - offset);
            Ca[] fish = [.. Biting(t, born * data.CanBang.BuocMoiPhutGame)];
            if (fish.Length == 0) continue;
            Ca species = Pick(fish, Roll(2));
            bool leader = Roll(3) < Rod.DauDan;
            found.Add(new FishShadow(t, Math.Min(2, species.Size() + (leader ? 1 : 0)), leader, species.Mon, id));
        }
        int hour = minute / 60;
        if (water.Count > 0 && !state.BongMatList.Contains(LegendCaught) && !state.BongMatList.Contains(LegendKey + hour))
            foreach (Ca legend in data.Ca.Where(f => f.Cu is { } cu && cu.Vung == state.VungId))
            {
                Tile t = water[(int)(Dice.Roll(game.Ngay, region, hour, Dice.NumberOf(legend.Mon)) * water.Count)];
                if (!legend.Bites(map.GroundAt(t).Id, calendar.Season, data.CanBang.TimeAt(game.BuocTrongNgay), calendar.IsRaining)) continue;
                found.RemoveAll(s => s.Tile == t);
                found.Add(new FishShadow(t, 3, false, legend.Mon, LegendKey + hour));
                break;
            }
        return _shadows = found;
    }

    public FishFight? Fight => player.CauCa is { Keo: true } line && data.CanBang.CauCa.Keo is { } rules
        ? new FishFight(line.O, Legend(line.Mon) == null ? line.Co : 3, line.Nhip, Needed(line, rules), line.Co >= 2 && line.Buoc >= Thrash(line, rules), line.Do > 0)
        : null;

    /// <summary>
    /// Thả câu. Cạnh bóng cá thì được đúng con đó; chỗ trống thì chỉ được loài cỡ nhỏ nhất đang ăn mồi. Con nào và chờ bao lâu
    /// định ngay lúc thả. Chỉ gọi khi <see cref="CanCast"/>, hoặc để thả lại khi đang câu.
    /// </summary>
    public void Cast(Tile t)
    {
        player.SoLanCau++;
        double Roll(int what) => Dice.Roll(game.Ngay, Dice.NumberOf(state.VungId), t.X, t.Y, player.SoLanCau, what);

        if (Target() is { } shadow)
        {
            Ca species = data.Ca.First(f => f.Mon == shadow.ItemId);
            bool broken = Broken && shadow.Size >= 1;
            if (broken || species.Cu is { } legend && (RodInHand?.Id != legend.Can || Broken))
            {
                state.BongMatList.Add(shadow.Key);
                player.CauCa = null;
                events.Add(new FishTooStrong(shadow.Tile, broken));
                return;
            }
            player.CauCa = new CauCa(shadow.Tile, shadow.ItemId, Steps(Between(ShadowRules!.GiayCan, Roll(2))),
                Co: data.CanBang.CauCa.Keo == null ? 0 : Math.Min(2, shadow.Size), DauDan: shadow.Leader, Dai: Length(species, shadow.Leader, Roll(3)), Bong: shadow.Key);
            events.Add(new LineCast(shadow.Tile));
            return;
        }
        Ca[] fish = [.. Biting(t)];
        if (fish.Length == 0)   // bóng vừa làm sợ là con duy nhất quanh đây
        {
            player.CauCa = null;
            return;
        }
        if (ShadowRules != null) fish = [.. fish.Where(f => f.Size() == fish.Min(other => other.Size()))];
        Ca caught = Pick(fish, Roll(1));
        player.CauCa = new CauCa(t, caught.Mon, Steps(Between(data.CanBang.CauCa.GiayCho, Roll(2))),
            Co: ShadowRules == null || data.CanBang.CauCa.Keo == null ? 0 : caught.Size(), Dai: keepsBook ? Length(caught, false, Roll(3)) : 0);
        events.Add(new LineCast(t));
    }

    /// <summary>Phím E lúc đang câu: chờ phao thì thu lại thả lại, phao chìm thì giật, đang kéo thì kéo một nhịp.</summary>
    public void Pull()
    {
        CauCa line = player.CauCa!;
        if (line.Keo) Reel(line);
        else if (!line.IsBiting()) Scare(line);
        else if (line.Co == 0 || data.CanBang.CauCa.Keo == null) Land(line);
        else
        {
            player.CauCa = line with { Keo = true, Nhip = 0, Buoc = 0, Vong = 0, Lo = 0, Do = 0 };
            events.Add(new FishHooked(line.O, line.Co));
        }
    }

    /// <summary>Một bước của lõi. Đi khỏi chỗ thì thu câu, trừ lúc đang kéo.</summary>
    public void Step(MoveInput move)
    {
        if (player.CauCa is not { } line) return;
        if (line.Keo)
        {
            Tug(line);
            return;
        }
        if (!move.IsStill)
        {
            Stop();
            return;
        }
        player.CauCa = line = line with { Cho = line.Cho - 1 };
        if (line.Cho == 0) events.Add(new FishBit(line.O));
        else if (line.Cho <= -Steps(keepsBook ? Rod.GiayCan : data.CanBang.CauCa.GiayCan)) Scare(line);
    }

    public void Stop() => player.CauCa = null;

    /// <summary>Giật sớm hoặc để lỡ: con đó bỏ đi, câu thả lại ngay.</summary>
    private void Scare(CauCa line)
    {
        Forget(line);
        Cast(line.O);
    }

    private void Reel(CauCa line)
    {
        ChiSoKeoCa rules = data.CanBang.CauCa.Keo!;
        if (line.Co == 1)
        {
            if (line.Nhip + 1 >= Needed(line, rules)) Land(line);
            else player.CauCa = line with { Nhip = line.Nhip + 1, Buoc = 0 };
            return;
        }
        if (line.Do > 0) Escape(line);
        else if (line.Buoc < Thrash(line, rules)) player.CauCa = line with { Do = Steps(rules.GiayDo) };
        else if (line.Nhip + 1 >= Needed(line, rules)) Land(line);
        else player.CauCa = line with { Nhip = line.Nhip + 1, Buoc = 0, Vong = line.Vong + 1, Lo = 0 };
    }

    private void Tug(CauCa line)
    {
        ChiSoKeoCa rules = data.CanBang.CauCa.Keo!;
        line = line with { Buoc = line.Buoc + 1, Do = Math.Max(0, line.Do - 1) };
        if (line.Co == 1)
        {
            if (line.Buoc < Steps(rules.GiayGianh)) player.CauCa = line;
            else if (line.Nhip == 0) Escape(line);
            else player.CauCa = line with { Nhip = line.Nhip - 1, Buoc = 0 };
            return;
        }
        if (line.Buoc < Thrash(line, rules) + Bubble(line, rules)) player.CauCa = line;
        else if (line.Lo + 1 >= rules.LoBot) Escape(line);
        else player.CauCa = line with { Buoc = 0, Vong = line.Vong + 1, Lo = line.Lo + 1 };
    }

    private CaCu? Legend(string item) => data.Ca.FirstOrDefault(f => f.Mon == item)?.Cu;

    private int Needed(CauCa line, ChiSoKeoCa rules) => Legend(line.Mon)?.Nhip ?? (line.Co >= 2 ? Rod.NhipTo > 0 ? Rod.NhipTo : rules.NhipTo : rules.NhipVua);

    /// <summary>Lượt này cá sủi bọt mấy bước. Cần yếu thì chỉ hở một thoáng.</summary>
    private int Bubble(CauCa line, ChiSoKeoCa rules) => Rod.GiayBot is not { } range ? Steps(rules.GiayBot)
        : Steps(Between(range, Dice.Roll(game.Ngay, Dice.NumberOf(state.VungId), line.O.X, line.O.Y, player.SoLanCau, line.Vong, 1)));

    /// <summary>Lượt này cá vùng mấy bước rồi mới sủi bọt.</summary>
    private int Thrash(CauCa line, ChiSoKeoCa rules) =>
        Steps(Between(rules.GiayVung, Dice.Roll(game.Ngay, Dice.NumberOf(state.VungId), line.O.X, line.O.Y, player.SoLanCau, line.Vong)));

    private void Escape(CauCa line)
    {
        Forget(line);
        player.CauCa = null;
        events.Add(new FishEscaped(line.O, line.Co));
        Wear(line);
    }

    private void Land(CauCa line)
    {
        Forget(line);
        if (Legend(line.Mon) != null) state.BongMatList.Add(LegendCaught);
        player.CauCa = null;
        for (int i = 0; i < (line.DauDan ? 2 : 1); i++) storage.TakeInHand(line.Mon, movement.StandingTile());
        Wear(line);
        if (!keepsBook)
        {
            events.Add(new FishCaught(line.Mon, line.O));
            return;
        }
        int at = game.SoCaList.FindIndex(c => c.Mon == line.Mon);
        DaCau before = at < 0 ? new DaCau(line.Mon, 0, 0, false) : game.SoCaList[at];
        DaCau after = new(line.Mon, before.So + (line.DauDan ? 2 : 1), Math.Max(before.DaiNhat, line.Dai), before.DauDan || line.DauDan);
        if (at < 0) game.SoCaList.Add(after);
        else game.SoCaList[at] = after;
        events.Add(new FishCaught(line.Mon, line.O) { Length = line.Dai, Leader = line.DauDan, NewSpecies = at < 0, Record = at >= 0 && line.Dai > before.DaiNhat });
    }

    /// <summary>Con cá lên bờ hoặc sổng thì cần mòn theo cỡ. Chỉ cần của người chơi mòn.</summary>
    private void Wear(CauCa line)
    {
        if (!keepsBook || RodInHand is not { Cau: { Ben: > 0, Mon: { Count: > 0 } wear } rod } tool) return;
        int before = RodSystem.WearOf(game, tool.Id), size = Legend(line.Mon) != null ? 3 : line.Co;
        int after = Math.Min(rod.Ben, before + wear[Math.Min(size, wear.Count - 1)]);
        if (after == before) return;
        RodSystem.SetWear(game, tool.Id, after);
        if (after == rod.Ben) events.Add(new RodBroke(tool.Id));
        else if (before <= rod.Ben * 4 / 5 && after > rod.Ben * 4 / 5) events.Add(new RodWorn(tool.Id));
    }

    private void Forget(CauCa line)
    {
        if (line.Bong is { } key && !state.BongMatList.Contains(key)) state.BongMatList.Add(key);
    }

    /// <summary>Con đầu đàn dài nhất loài: nửa trên của khoảng.</summary>
    private static int Length(Ca fish, bool leader, double roll) =>
        fish.Dai is not { } range ? 0 : (int)Math.Round(Between([range[0], range[1]], fish.Cu != null ? roll : leader ? 0.5 + roll / 2 : roll * 0.8));

    private static double Between(IReadOnlyList<double> range, double roll) => range[0] + roll * (range[1] - range[0]);

    private static double Between(int[] range, double roll) => range[0] + roll * (range[1] - range[0]);

    private static Ca Pick(Ca[] fish, double roll)
    {
        double left = roll * fish.Sum(f => f.HeSo);
        return fish.First(f => (left -= f.HeSo) < 0);
    }

    /// <summary>Ô nước mà từ một ô đất quăng thẳng tới được. Chỉ xét nền và cây đá có sẵn trên bản đồ, nên lúc nào tính cũng ra như nhau.</summary>
    private IReadOnlyList<Tile> Reachable()
    {
        if (_reachable != null && _reachableSeason == calendar.Season) return _reachable;
        _reachableSeason = calendar.Season;
        bool Bank(Tile t) => map.Contains(t) && map.GroundAt(t) is { Di: true, Cau: false } && map.OriginalResourceAt(t) == null;
        List<Tile> water = [];
        for (int y = 0; y < map.Rows; y++)
            for (int x = 0; x < map.Cols; x++)
            {
                Tile t = new(x, y);
                if (IsWater(t) && Enumerable.Range(1, 3).Any(d => Bank(new(x - d, y)) || Bank(new(x + d, y)) || Bank(new(x, y - d)) || Bank(new(x, y + d)))) water.Add(t);
            }
        return _reachable = water;
    }

    /// <summary>Các loài đang ăn mồi lúc này ở ô nước này.</summary>
    private IEnumerable<Ca> Biting(Tile t) => Biting(t, game.BuocTrongNgay);

    private IEnumerable<Ca> Biting(Tile t, int step) => data.Ca.Where(f => f.Cu == null && f.Bites(map.GroundAt(t).Id, calendar.Season, data.CanBang.TimeAt(step), calendar.IsRaining));

    private int Steps(double seconds) => Math.Max(1, (int)Math.Round(seconds * data.CanBang.BuocMoiGiay));
}
