using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một vệt chân của hôm nay.</summary>
public sealed record VetChan(string Loai, IReadOnlyList<Tile> O);

/// <summary>Vòng ngắm lúc này, cho màn hình vẽ.</summary>
/// <param name="Rong">1 là rộng nhất, 0 là khít.</param>
public readonly record struct NgamNow(Tile O, double Rong, bool Khit);

/// <summary>
/// Săn ở vùng có thú: con thú ra ăn rồi nghe ngóng, dấu chân mỗi sáng một khác, bẫy, và lúc giương cung. Chỉ người chơi làm thú sợ.
/// Mọi điều tình cờ đều tính từ ngày, bước và ô, nên cùng một chuỗi lệnh thì ra cùng kết quả.
/// </summary>
internal sealed class WildSystem(
    GameData data, GameState game, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, StorageSystem storage, BagSystem bag, List<IGameEvent> events)
{
    private const int TrailLength = 4;
    private readonly BanDo _def = data.BanDo[state.BanDo];

    private ChiSoSan Rules => data.CanBang.San!;
    private bool IsOn => data.CanBang.San != null && _def.Thu.Count > 0;
    private int Now => game.BuocTrongNgay;

    public int Population(string animal) => state.ThuList.Find(s => s.Mon == animal)?.So ?? data.ThuRung[animal].SoCon;

    private void SetPopulation(string animal, int count)
    {
        state.ThuList.RemoveAll(s => s.Mon == animal);
        if (count < data.ThuRung[animal].SoCon) state.ThuList.Add(new SoHang(animal, Math.Max(0, count)));
    }

    public void Step(MoveInput move)
    {
        if (!IsOn) return;
        foreach (string id in _def.Thu)
            if (data.ThuRung[id].Cung) StepAnimal(data.ThuRung[id], move);
        StepAim(move);
    }

    private void StepAnimal(ThuRung def, MoveInput move)
    {
        int slot = state.ConThuList.FindIndex(a => a.Loai == def.Id);
        TrangThaiThu? animal = slot < 0 ? null : state.ConThuList[slot];
        if (animal is { Dang: DangThu.CHAY, ConLai: > 0 })
        {
            state.ConThuList[slot] = animal with { ConLai = animal.ConLai - 1 };
            return;
        }
        if (animal?.RaLai > Now) return;
        if (animal is null or { RaLai: not null })
        {
            Appear(def, slot, animal == null ? 0 : animal.Lan + 1);
            return;
        }
        if (!IsOutNow(def))
        {
            state.ConThuList.RemoveAt(slot);
            return;
        }

        double distance = DistanceTo(animal.O);
        bool moving = !move.IsStill;
        if (moving && distance < Rules.TamChay
            || moving && animal.Dang == DangThu.NGO && distance <= def.TamMat)
            Flee(slot);
        else if (animal.Dang == DangThu.AN && moving && !move.Khe && distance <= def.TamTai || animal.Dang == DangThu.AN && animal.ConLai <= 1)
            state.ConThuList[slot] = animal with { Dang = DangThu.NGE, ConLai = Steps(Rules.GiayChuaRo) };
        else if (animal.ConLai > 1)
            state.ConThuList[slot] = animal with { ConLai = animal.ConLai - 1 };
        else if (animal.Dang == DangThu.NGE)
            state.ConThuList[slot] = animal with { Dang = DangThu.NGO, ConLai = Math.Max(1, Between(Rules.GiayNgo, def.Id) - Steps(Rules.GiayChuaRo)) };
        else
            state.ConThuList[slot] = animal with { Dang = DangThu.AN, ConLai = Between(Rules.GiayAn, def.Id) };
    }

    private bool IsOutNow(ThuRung def) => def.Gio!.Any(range => range.Contains(data.CanBang.TimeAt(Now)));

    private void Appear(ThuRung def, int slot, int time)
    {
        if (!IsOutNow(def) || Population(def.Id) <= 0) return;
        Tile[] spots = [.. _def.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => IsFree(t) && DistanceTo(t) > def.TamTai + 2)];
        if (spots.Length == 0) return;
        Tile spot = spots[(int)(Dice.Roll(game.Ngay, Dice.NumberOf(def.Id), time) * spots.Length)];
        TrangThaiThu animal = new(def.Id, spot, DangThu.AN, Between(Rules.GiayAn, def.Id), time);
        if (slot < 0) state.ConThuList.Add(animal);
        else state.ConThuList[slot] = animal;
    }

    private void Flee(int slot)
    {
        TrangThaiThu animal = state.ConThuList[slot];
        state.ConThuList[slot] = animal with { Dang = DangThu.CHAY, ConLai = Steps(1), RaLai = ReturnAt() };
        if (player.Ngam?.Loai == animal.Loai) player.Ngam = null;
        events.Add(new AnimalFled(animal.Loai, animal.O));
    }

    private int ReturnAt() => Now + Rules.GioTroLai * 60 * data.CanBang.BuocMoiPhutGame;

    private int Steps(double seconds) => Math.Max(1, (int)Math.Round(seconds * data.CanBang.BuocMoiGiay));

    private int Between(IReadOnlyList<double> seconds, string animal) =>
        Steps(seconds[0] + (seconds[1] - seconds[0]) * Dice.Roll(game.Ngay, Dice.NumberOf(animal), Now));

    /// <summary>Từ chân người chơi tới giữa ô.</summary>
    private double DistanceTo(Tile t) => Math.Sqrt(Math.Pow(t.X + 0.5 - player.X, 2) + Math.Pow(t.Y + 0.5 - player.Y, 2));

    /// <summary>Ô cỏ trống: thú đứng ăn và bẫy đặt được.</summary>
    private bool IsFree(Tile t) =>
        map.IsWalkable(t) && map.GroundAt(t).Xay && map.ResourceAt(t) == null && map.BuildingOn(t) == null
        && !state.DongList.Exists(d => d.O == t) && !state.BayList.Exists(b => b.O == t);

    // ----- Cung -----

    private IEnumerable<CongCu> OwnedBows => data.CongCu.Values.Where(t => t.Cung != null && game.CongCuList.Contains(t.Id));

    /// <summary>Cung tốt nhất còn dùng được, null nếu không còn cây nào.</summary>
    private CongCu? Bow => OwnedBows.Where(t => RodSystem.WearOf(game, t.Id) < t.Cung!.Ben).MaxBy(t => t.Cung!.Tam);

    private double Range => Bow?.Cung!.Tam ?? Rules.TamBan;

    /// <summary>Có cung mà cây nào cũng hỏng.</summary>
    public bool BowsAreBroken => Bow == null && OwnedBows.Any();

    /// <summary>Đang đi khẽ và có con thú ngay trước mặt, nhưng cung hỏng cả.</summary>
    public bool WantsToShootWithBrokenBow => IsOn && player.DiKhe && BowsAreBroken && InSight().Any();

    public bool IsAiming => player.Ngam != null;

    public Tile? AimTile => player.Ngam is { } aim ? Out(aim.Loai)?.O : null;

    private TrangThaiThu? Out(string animal) => state.ConThuList.Find(a => a.Loai == animal && a.RaLai == null);

    /// <summary>Con thú giương cung bắn được lúc này: đang đi khẽ, nó ở trước mặt, đủ gần, không có gì chắn. Con gần nhất.</summary>
    public TrangThaiThu? Target()
    {
        if (!IsOn || !player.DiKhe || player.Ngam != null || BowsAreBroken) return null;
        return InSight().OrderBy(a => DistanceTo(a.O)).FirstOrDefault();
    }

    private IEnumerable<TrangThaiThu> InSight() => state.ConThuList.Where(a => a.RaLai == null && DistanceTo(a.O) <= Range && IsAhead(a.O) && IsClearShot(a.O));

    private bool IsAhead(Tile t)
    {
        (int fx, int fy) = player.Huong switch { Huong.Len => (0, -1), Huong.Phai => (1, 0), Huong.Xuong => (0, 1), _ => (-1, 0) };
        double x = t.X + 0.5 - player.X, y = t.Y + 0.5 - player.Y;
        double along = x * fx + y * fy;
        return along > 0 && Math.Abs(x * fy - y * fx) <= along;
    }

    private bool IsClearShot(Tile target)
    {
        double x = target.X + 0.5 - player.X, y = target.Y + 0.5 - player.Y;
        int parts = (int)Math.Ceiling(Math.Sqrt(x * x + y * y) * 4);
        Tile from = new((int)Math.Floor(player.X), (int)Math.Floor(player.Y));
        for (int i = 1; i < parts; i++)
        {
            Tile t = new((int)Math.Floor(player.X + x * i / parts), (int)Math.Floor(player.Y + y * i / parts));
            if (t != from && t != target && Blocks(t)) return false;
        }
        return true;
    }

    /// <summary>Tên bay qua được mặt nước, không qua được cây, tre, đá, nhà.</summary>
    private bool Blocks(Tile t) => map.ResourceAt(t)?.Di == false || map.BuildingOn(t) != null || map.GroundAt(t) is { Di: false, Cau: false };

    /// <summary>Con thú đang ngẩng đầu thì giương lên là nó chạy.</summary>
    public void Draw(TrangThaiThu target)
    {
        events.Add(new BowDrawn(target.O));
        int slot = state.ConThuList.FindIndex(a => a.Loai == target.Loai);
        if (target.Dang == DangThu.AN) player.Ngam = new TrangThaiNgam(target.Loai, 0);
        else Flee(slot);
    }

    private void StepAim(MoveInput move)
    {
        if (player.Ngam is not { } aim) return;
        int slot = state.ConThuList.FindIndex(a => a.Loai == aim.Loai && a.RaLai == null);
        // Bước đi là hạ cung.
        if (slot < 0 || !move.IsStill)
        {
            player.Ngam = null;
            return;
        }
        int? left = aim.NgoCon - 1 ?? (state.ConThuList[slot].Dang == DangThu.AN ? null : Steps(Rules.GiayNgoKhiNgam));
        if (left <= 0) Flee(slot);
        else player.Ngam = aim with { Buoc = aim.Buoc + 1, NgoCon = left };
    }

    /// <summary>Vòng khép, đứng khít một lát, mở ra, rồi khép lại.</summary>
    private (double Wide, bool Tight) Ring(TrangThaiNgam aim, Tile target)
    {
        int close = data.CanBang.StepsFor(RuleIds.GiuongCung);
        double far = Math.Clamp((DistanceTo(target) - Rules.TamKhit[0]) / (Rules.TamKhit[1] - Rules.TamKhit[0]), 0, 1);
        int tight = Steps(Rules.GiayKhit[0] + (Rules.GiayKhit[1] - Rules.GiayKhit[0]) * far);
        int open = Steps(Rules.GiayMo);
        int at = aim.Buoc % (close + tight + open);
        return at < close ? (1 - (double)at / close, false) : at < close + tight ? (0, true) : ((double)(at - close - tight) / open, false);
    }

    public NgamNow? Aim => player.Ngam is { } aim && Out(aim.Loai) is { } animal ? Ring(aim, animal.O) is var (wide, tight) ? new NgamNow(animal.O, wide, tight) : null : null;

    /// <summary>Thả tên: vòng đang khít thì được, không thì con thú chạy.</summary>
    public void Shoot()
    {
        TrangThaiNgam aim = player.Ngam!;
        int slot = state.ConThuList.FindIndex(a => a.Loai == aim.Loai && a.RaLai == null);
        TrangThaiThu animal = state.ConThuList[slot];
        bool hit = Ring(aim, animal.O).Tight;
        WearBow();
        player.Ngam = null;
        events.Add(new ArrowShot(animal.Loai, animal.O, hit));
        if (!hit)
        {
            Flee(slot);
            return;
        }
        SetPopulation(animal.Loai, Population(animal.Loai) - 1);
        state.ConThuList[slot] = animal with { Dang = DangThu.CHAY, ConLai = 0, RaLai = ReturnAt() };
        storage.Drop(data.ThuRung[animal.Loai].Ra, animal.O);
    }

    private void WearBow()
    {
        if (Bow is not { } bow) return;
        int wear = RodSystem.WearOf(game, bow.Id) + 1;
        RodSystem.SetWear(game, bow.Id, wear);
        if (wear >= bow.Cung!.Ben) events.Add(new RodBroke(bow.Id));
    }

    // ----- Bẫy -----

    public bool CanSet(Tile t) =>
        IsOn && bag.Has(Rules.Bay) && (player.DangChon == null || player.DangChon == Rules.Bay) && state.BayList.Count < Rules.BayNhieuNhat && IsFree(t);

    public void Set(Tile t)
    {
        bag.Take(Rules.Bay, 1);
        state.BayList.Add(new TrangThaiBay(t));
    }

    public bool CanLift(Tile t) => data.CanBang.San != null && state.BayList.Exists(b => b.O == t) && bag.RoomFor(data.CanBang.San.Bay) > 0;

    public void Lift(Tile t)
    {
        TrangThaiBay trap = state.BayList.Find(b => b.O == t)!;
        state.BayList.Remove(trap);
        bag.Add(Rules.Bay, 1);
        if (trap.Thu is { } animal) storage.Drop(data.ThuRung[animal].Ra, t);
    }

    // ----- Sáng ra -----

    /// <summary>Gọi trước khi sang ngày: bẫy đặt trên vệt chân dễ sập hơn, đàn thưa thì về dần.</summary>
    public void Night()
    {
        if (!IsOn) return;
        IReadOnlyList<VetChan> trails = Trails(data, _def, game.Ngay);
        for (int i = 0; i < state.BayList.Count; i++)
        {
            TrangThaiBay trap = state.BayList[i];
            if (trap.Thu != null) continue;
            string? caught = trails.FirstOrDefault(v => data.ThuRung[v.Loai].Bay && Population(v.Loai) > 0 && v.O.Contains(trap.O)) is { } trail
                ? Dice.Roll(game.Ngay, trap.O.X, trap.O.Y, 1) < Rules.TrungTrenVet ? trail.Loai : null
                : Stray(trap.O);
            if (caught == null) continue;
            state.BayList[i] = trap with { Thu = caught };
            SetPopulation(caught, Population(caught) - 1);
        }
        if (game.Ngay % Rules.VeLaiDem == 0)
            foreach (string animal in _def.Thu)
                if (Population(animal) < data.ThuRung[animal].SoCon) SetPopulation(animal, Population(animal) + 1);
        state.ConThuList.Clear();
    }

    private string? Stray(Tile t)
    {
        if (Dice.Roll(game.Ngay, t.X, t.Y, 2) >= Rules.TrungChoKhac) return null;
        string[] about = [.. _def.Thu.Where(id => data.ThuRung[id].Bay && Population(id) > 0)];
        return about.Length == 0 ? null : about[(int)(Dice.Roll(game.Ngay, t.X, t.Y, 3) * about.Length)];
    }

    /// <summary>Vệt chân của một ngày, chỉ tính từ bản đồ và ngày nên không phải lưu.</summary>
    public static IReadOnlyList<VetChan> Trails(GameData data, BanDo map, int day)
    {
        char SymbolAt(Tile t) => map.Nen[t.Y][t.X];
        bool Inside(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < map.KichThuoc.Cols && t.Y < map.KichThuoc.Rows;
        bool Open(Tile t) => Inside(t) && data.ODat.Values.FirstOrDefault(o => o.KyHieu == SymbolAt(t)) is { Di: true, Xay: true };

        List<VetChan> trails = [];
        Tile[] open = [.. map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(Open)];
        foreach (string id in map.Thu)
        {
            ThuRung def = data.ThuRung[id];
            Tile[] starts = open;
            if (def.Gan is { } near && data.TaiNguyen[near].KyHieu is var symbol)
                starts = [.. open.Where(t => new TileSize(5, 5).TilesFrom(new Tile(t.X - 2, t.Y - 2)).Any(n => Inside(n) && SymbolAt(n) == symbol))];
            for (int i = 0; i < def.Vet && starts.Length > 0; i++)
            {
                List<Tile> tiles = [starts[(int)(Dice.Roll(day, Dice.NumberOf(id), i) * starts.Length)]];
                int way = (int)(Dice.Roll(day, Dice.NumberOf(id), i, 1) * 4);
                for (int k = 1; k < TrailLength; k++)
                    // Thẳng tiếp, vướng thì rẽ.
                    for (int turn = 0; turn < 4; turn++)
                    {
                        (int dx, int dy) = ((way + turn) % 4) switch { 0 => (1, 0), 1 => (0, 1), 2 => (-1, 0), _ => (0, -1) };
                        Tile next = new(tiles[^1].X + dx, tiles[^1].Y + dy);
                        if (!Open(next) || tiles.Contains(next)) continue;
                        tiles.Add(next);
                        way = (way + turn) % 4;
                        break;
                    }
                trails.Add(new VetChan(id, tiles));
            }
        }
        return trails;
    }
}
