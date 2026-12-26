using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Một kiểu người chơi.</summary>
/// <param name="ThinkSeconds">Đứng nghĩ mấy giây giữa hai việc.</param>
/// <param name="Detour">Đi vòng: quãng đường thật dài gấp mấy lần đường ngắn nhất.</param>
/// <param name="ReadSeconds">Mỗi bảng, mỗi khung trò chuyện đọc mất mấy giây. Lúc đó giờ trong game dừng.</param>
/// <param name="BedHour">Tới giờ này thì về ngủ dù còn việc.</param>
/// <param name="PlansAhead">Gom hàng trước cho mấy công trình.</param>
internal sealed record PlayStyle(double ThinkSeconds, double Detour, double ReadSeconds, int BedHour, int PlansAhead);

/// <summary>Một ngày đã chơi.</summary>
/// <param name="Minutes">Số phút thật đã ngồi chơi, không tính lúc ngủ.</param>
/// <param name="BedTime">Đi ngủ lúc mấy giờ trong game.</param>
/// <param name="News">Những điều lần đầu thấy trong ngày, theo thứ tự.</param>
internal sealed record PlayedDay(int Day, double Minutes, ClockTime BedTime, IReadOnlyList<string> News, string Stock);

/// <summary>
/// Máy chơi thử dữ liệu thật để đo nhịp game. Chỉ dùng những gì phần hình cũng dùng: đi từng bước, bấm E từng việc, xem
/// trạng thái. Luôn làm việc gấp nhất trước, hết việc thì đi ngủ, nên nhanh hơn người thật.
/// </summary>
internal sealed class AutoPlayer(GameData data, PlayStyle style, IReadOnlyList<string> buildOrder, bool withCompanions = false)
{
    private const string Corn = "ngo", CornSeed = "hat_ngo";
    private const int CornForAnimals = 20, KeepForBuildings = 2;

    private readonly Simulation _sim = Simulation.NewGame(data, withCompanions);
    private readonly HashSet<string> _seen = [], _toldToday = [];
    private readonly List<string> _news = [];
    private readonly List<string> _toBuild = [.. buildOrder];
    private double _seconds;
    private bool _tradedToday;

    public ISimulation Sim => _sim;

    /// <summary>Chỗ kẹt của người chơi máy, và số lần họ làm từng việc.</summary>
    public List<CompanionStuck> Problems { get; } = [];
    public Dictionary<string, int> Did { get; } = [];

    public List<PlayedDay> Play(int days)
    {
        List<PlayedDay> log = [];
        for (int day = 1; day <= days; day++) log.Add(PlayDay());
        return log;
    }

    private PlayedDay PlayDay()
    {
        (_seconds, _tradedToday) = (0, false);
        _toldToday.Clear();
        if (_sim.IsRaining) See("mưa");
        if (_sim.BoatIsHere) News($"thuyền ghé");
        while (Now.Minutes < style.BedHour * 60 && DoSomething()) Think();

        if (Hand is { } stuck) News($"đi ngủ mà tay còn ôm {stuck.Mon}");
        Go(Main, HomeDoor());
        PlayedDay day = new(_sim.State.Ngay, _seconds / 60, Now, [.. _news], Stock());
        _news.Clear();
        _sim.DrainEvents();
        _sim.Execute(new Sleep());
        ReadEvents();
        return day;
    }

    /// <summary>Việc gấp nhất lúc này. False là hôm nay hết việc.</summary>
    private bool DoSomething() =>
        FillHand() || PutAway() || LayDown() || GiveRelic() || Greet() || Harvest() || Sow() || Water() || Feed() || Place() || Trade() || Dig() || Haul() || Gather() || WaitForHelper() || Place();

    // ---- Từng việc ----

    private bool PutAway()
    {
        if (Hand is not { } hand) return false;
        if (data.Mon[hand.Mon].Loai == RuleIds.DoUot)
            return Yards().SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O)).Any(t => Do(RuleIds.Phoi, Main, t));
        return Storages(hand.Mon).OrderBy(c => Distance(c.O)).Any(c => Do(RuleIds.CatKho, Main, data.CongTrinh[c.Loai].DoorAt(c.O)));
    }

    /// <summary>Không kho nào còn chỗ cho món đang ôm thì đặt xuống cho rảnh tay.</summary>
    private bool LayDown() => Hand is { } hand && !CanPutAway(hand.Mon) && _sim.Execute(new PutDown()) == Result.OK && See("kho đầy");

    /// <summary>Tay còn chỗ mà cùng món nằm ngay gần thì nhặt luôn cho đầy.</summary>
    private bool FillHand() =>
        Hand is { } hand && hand.So < _sim.CarryLimit
        && Piles(_sim.Region).Where(d => d.Mon == hand.Mon && Distance(d.O) <= 8).OrderBy(d => Distance(d.O)).ToArray().Any(d => Do(RuleIds.Nhat, Here.VungId, d.O));

    private bool Haul()
    {
        if (Hand != null) return false;
        IReadOnlyDictionary<string, int> wanted = Shortage(1);
        foreach ((TrangThaiVung region, TrangThaiDong pile) in _sim.State.Vung.SelectMany(v => Piles(v).Select(d => (v, d)))
            .Where(p => CanPutAway(p.d.Mon))
            .OrderBy(p => !wanted.ContainsKey(p.d.Mon)).ThenBy(p => p.v != _sim.Region).ThenBy(p => Distance(p.d.O)).ToArray())
            if (Do(RuleIds.Nhat, region.VungId, pile.O)) return true;
        return false;
    }

    private bool Harvest() => Crops().Where(IsRipe).Any(c => Do(RuleIds.Gat, Main, c.O) && See($"gặt {c.Cay}"));

    private bool Water() => !_sim.IsRaining && Crops().Where(c => !IsRipe(c) && !c.DaTuoi && !data.Cay[c.Cay].Ngap).Any(c => Do(RuleIds.Tuoi, Main, c.O));

    private bool Sow() => data.Cay.Values.Any(crop => InBag(crop.Hat) > 0 && FreeFields(crop.Ngap).Any(t =>
        _sim.Execute(new SelectItem(crop.Hat)) == Result.OK && Do(RuleIds.Gieo, Main, t) && See($"gieo {crop.Id}")));

    private bool Feed() => _sim.State.Vung.Any(v => v.VatNuoi.Any(a => !a.DaAn)) && _sim.InStock(Corn) > 0
        && Finished(Village).Where(c => Village.VatNuoi.Any(a => a.Chuong == c.Id && !a.DaAn)).Any(c => Do(RuleIds.ChoAn, Main, data.CongTrinh[c.Loai].DoorAt(c.O)));

    private bool Dig() => data.BanDo[Village.BanDo].NenHoang.Where(n => !data.NenHoang[n.Loai].QuaDem || Village.NenHoang.All(p => p.O != n.O || p.NgayXongLop != _sim.State.Ngay))
        .Any(n => data.NenHoang[n.Loai].KichThuoc.TilesFrom(n.O).Any(t => Do(RuleIds.DonNen, Main, t)));

    private bool GiveRelic()
    {
        if (_sim.State.NguoiChoi.Tui.FirstOrDefault(s => Collector(s.Mon) != null) is not { } relic || !MeetPerson(Collector(relic.Mon)!)) return false;
        Read();
        return _sim.Execute(new GiveRelic(relic.Mon)) == Result.OK && See($"chuyện {relic.Mon}");
    }

    /// <summary>Mỗi ngày chào mỗi người một câu.</summary>
    private bool Greet()
    {
        if (Village.DanLang.FirstOrDefault(p => data.DanLang[p.Loai].Loi != null && !_toldToday.Contains(p.Loai)) is not { } person) return false;
        _toldToday.Add(person.Loai);
        if (!MeetPerson(person.Loai)) return true;
        Read();
        // Chuyện chỉ kể ngày mưa là chuyện mới; các câu khác nhắc việc nên không tính.
        if (_sim.TalkHere()?.Lines[0] is { } line && data.DanLang[person.Loai].Loi!.First(l => l.Id == line).Khi is { Mua: true, TuNgay: not null }) See($"nghe {line}");
        return true;
    }

    private bool Place()
    {
        if (NextToBuild is not { } next || _sim.Missing(next).Count > 0) return false;
        Go(Main, HomeDoor());
        BanDo map = data.BanDo[Village.BanDo];
        TrangThaiCongTrinh storage = Village.CongTrinh.First(c => c.Ton != null);
        Tile[] sites = [.. new TileSize(map.KichThuoc.Cols, map.KichThuoc.Rows).TilesFrom(new Tile(0, 0)).OrderBy(t => Math.Abs(t.X - storage.O.X) + Math.Abs(t.Y - storage.O.Y))];
        if (sites.FirstOrDefault(t => _sim.Check(new PlaceBuilding(next, t)) == Result.OK, new Tile(-1, -1)) is not { X: >= 0 } site) return false;
        Read();
        _sim.Execute(new PlaceBuilding(next, site));
        _toBuild.Remove(next);
        News($"đặt {next}");
        return true;
    }

    /// <summary>Mỗi chuyến thuyền ra bến một lần: bán phần dư, rồi mua mạ, hạt đậu, vật liệu cho công trình kế tiếp, gà theo số tiền có.</summary>
    private bool Trade()
    {
        if (!_sim.BoatIsHere || _tradedToday) return false;
        Dictionary<string, int> spare = Spare();
        if (spare.Sum(s => s.Value * data.Thuyen.ThuMua[s.Key]) + _sim.State.Xu == 0) return false;
        _tradedToday = true;
        (TrangThaiVung region, Tile pier) = _sim.State.Vung.Select(v => (v, data.BanDo[v.BanDo].BenDo)).Where(p => p.BenDo != null).Select(p => (p.v, p.BenDo!.Value)).First();
        if (!Go(region.VungId, pier)) return false;
        Read();
        foreach ((string item, int amount) in spare)
            if (amount > 0) _sim.Execute(new SellGoods(item, amount));
        if (spare.Values.Any(n => n > 0)) See("bán hàng");
        foreach (Cay crop in data.Cay.Values.OrderByDescending(c => c.Ngap))
        {
            int fields = data.BanDo[Village.BanDo].Nen.Sum(row => row.Count(c => data.ODat.Values.Any(o => o.KyHieu == c && o.Gieo && o.Ngap == crop.Ngap)));
            while (InBag(crop.Hat) + Crops().Count(c => c.Cay == crop.Id) + data.Thuyen.LoBan <= fields && crop.Hat != CornSeed
                && _sim.Execute(new BuyItem(crop.Hat, data.Thuyen.LoBan)) == Result.OK) See($"mua {crop.Hat}");
        }
        if (NextToBuild is { } next)
            foreach (string item in _sim.Missing(next).Keys)
                while (_sim.Missing(next).ContainsKey(item) && _sim.Execute(new BuyItem(item, data.Thuyen.LoBanVatLieu)) == Result.OK) See($"mua {item}");
        foreach (string animal in data.Thuyen.BanVatNuoi.Keys)
            while (_sim.Execute(new BuyAnimal(animal)) == Result.OK) See($"mua {animal}");
        return true;
    }

    /// <summary>Gom món còn thiếu cho công trình kế tiếp, rồi các công trình sau nữa tùy người chơi tính xa tới đâu.</summary>
    private bool Gather()
    {
        for (int ahead = 1; ahead <= style.PlansAhead; ahead++)
            foreach (string item in Shortage(ahead).Keys)
                foreach (TaiNguyen resource in data.TaiNguyen.Values.Where(r => r.Ra.ContainsKey(item)))
                    foreach (TrangThaiVung region in _sim.State.Vung.OrderBy(v => v != _sim.Region))
                        if (Nearest(region, resource).Any(t => Do(resource.Viec, region.VungId, t))) return true;
        return false;
    }

    /// <summary>Chỉ còn thiếu đúng món dân làng đang gánh về thì đứng chờ, không ai đi ngủ lúc đó.</summary>
    private bool WaitForHelper()
    {
        if (NextToBuild is not { } next || Village.DanLang.All(p => p.Viec == null)) return false;
        IReadOnlyDictionary<string, int> missing = _sim.Missing(next);
        if (missing.Count == 0 || missing.Any(m => Village.DanLang.Where(p => p.Viec?.Mon == m.Key).Sum(p => p.Viec!.So) < m.Value)) return false;
        for (int i = 0; i < data.CanBang.BuocMoiGiay; i++) Step(default);
        return true;
    }

    // ---- Nhìn quanh ----

    private string Main => data.BanDo.Values.First(data.HasBed).VungId;
    private TrangThaiVung Village => _sim.State.Vung.First(v => v.VungId == Main);
    private TrangThaiVung Here => _sim.Region;
    private SoHang? Hand => _sim.State.NguoiChoi.Tay;
    private ClockTime Now => data.CanBang.TimeAt(_sim.State.BuocTrongNgay);
    private Tile Standing => new((int)Math.Floor(_sim.State.NguoiChoi.X), (int)Math.Floor(_sim.State.NguoiChoi.Y));

    private int Distance(Tile t) => Math.Abs(t.X - Standing.X) + Math.Abs(t.Y - Standing.Y);
    private string? NextToBuild => _toBuild.FirstOrDefault(id => data.CongTrinh[id].CapLang <= _sim.Level);
    private IEnumerable<TrangThaiCongTrinh> Finished(TrangThaiVung region) => region.CongTrinh.Where(c => data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));
    private IEnumerable<TrangThaiCongTrinh> Yards() => Finished(Village).Where(c => data.CongTrinh[c.Loai].Phoi != null);
    private IEnumerable<TrangThaiCongTrinh> Storages(string item) => Finished(Village).Where(c => c.Ton is { } stock
        && data.CongTrinh[c.Loai].Kho!.Loai.Contains(data.Mon[item].Loai) && stock.Values.Sum() < data.CongTrinh[c.Loai].Kho!.SucChua);

    private bool CanPutAway(string item) => data.Mon[item].Loai switch
    {
        RuleIds.DoNhe => true,
        RuleIds.DoUot => Yards().Any(),
        _ => Storages(item).Any(),
    };

    /// <summary>Các đống nhặt được: hàng đang phơi thì để yên.</summary>
    private IEnumerable<TrangThaiDong> Piles(TrangThaiVung region) => region.Dong.Where(d =>
        data.Mon[d.Mon].Loai != RuleIds.DoUot || !Yards().Any(c => region == Village && data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(d.O)));

    private TrangThaiRuong[] Crops() => [.. Village.Ruong.OrderBy(c => c.O.Y).ThenBy(c => c.O.Y % 2 == 0 ? c.O.X : -c.O.X)];
    private bool IsRipe(TrangThaiRuong crop) => crop.Lon >= data.Cay[crop.Cay].SoDemChin;
    private int InBag(string item) => _sim.State.NguoiChoi.Tui.Where(s => s.Mon == item).Sum(s => s.So);
    private string? Collector(string item) => data.DanLang.Values.FirstOrDefault(d => d.NhanDoCu?.Contains(item) == true)?.Id;

    private IEnumerable<Tile> FreeFields(bool flooded)
    {
        BanDo map = data.BanDo[Village.BanDo];
        return map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => data.ODat.Values.Any(o => o.KyHieu == map.Nen[t.Y][t.X] && o.Gieo && o.Ngap == flooded)
            && !Village.Ruong.Any(c => c.O == t) && !Village.Dong.Any(d => d.O == t));
    }

    /// <summary>Tài nguyên còn trên mặt đất ở vùng này, gần nhất trước.</summary>
    private IEnumerable<Tile> Nearest(TrangThaiVung region, TaiNguyen resource)
    {
        BanDo map = data.BanDo[region.BanDo];
        return map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => map.Nen[t.Y][t.X] == resource.KyHieu && !region.DaLay.Any(d => d.O == t)
            && !region.CongTrinh.Any(c => data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(t))).OrderBy(Distance);
    }

    /// <summary>Món còn thiếu cho chừng đó công trình kế tiếp, đã trừ hàng nằm trên đất và trên tay.</summary>
    private Dictionary<string, int> Shortage(int buildings) => _toBuild.Take(buildings).SelectMany(id => data.CongTrinh[id].ChiPhi)
        .GroupBy(c => c.Key).Select(g => (g.Key, Left: g.Sum(c => c.Value) - Owned(g.Key))).Where(m => m.Left > 0).ToDictionary(m => m.Key, m => m.Left);

    private int Owned(string item) => _sim.State.Total(item);

    /// <summary>Phần trong kho không cần cho việc dựng nhà và nuôi gà, làm tròn xuống theo lô bán.</summary>
    private Dictionary<string, int> Spare()
    {
        Dictionary<string, int> needed = _toBuild.Take(KeepForBuildings).SelectMany(id => data.CongTrinh[id].ChiPhi).GroupBy(c => c.Key).ToDictionary(g => g.Key, g => g.Sum(c => c.Value));
        needed[Corn] = needed.GetValueOrDefault(Corn) + CornForAnimals;
        return data.Thuyen.ThuMua.Keys.ToDictionary(item => item, item => Math.Max(0, _sim.InStock(item) - needed.GetValueOrDefault(item)) / data.Thuyen.LoThuMua * data.Thuyen.LoThuMua);
    }

    private Tile HomeDoor() => Village.CongTrinh.First(c => data.CongTrinh[c.Loai].ChoNgu) is var home ? data.CongTrinh[home.Loai].DoorAt(home.O) : default;

    // ---- Tay chân ----

    /// <summary>Đi tới đứng cạnh một ô, quay mặt vào và bấm E, nếu phím E đúng là làm việc này ở ô này.</summary>
    private bool Do(string action, string region, Tile t)
    {
        if (!FaceTile(region, t) || _sim.PeekInteract() is not { } hint || hint.ActionId != action || hint.Tile != t || _sim.Execute(new Interact()) != Result.OK) return false;
        while (_sim.State.NguoiChoi.DangLam != null) Step(default);
        return true;
    }

    private bool FaceTile(string region, Tile t)
    {
        if (Here.VungId != region && !Go(region, Entrance(region))) return false;
        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(Standing, _sim.Map.IsWalkable);
        Tile[] sides = [.. Paths.Neighbors(t).Where(steps.ContainsKey).OrderBy(n => steps[n])];
        if (sides.Length == 0 || !Go(region, sides[0])) return false;
        Step(new MoveInput(t.X - sides[0].X, t.Y - sides[0].Y));
        return true;
    }

    /// <summary>Tìm người này và đứng trước mặt. Người đang đi thì chờ thêm vài lần.</summary>
    private bool MeetPerson(string id)
    {
        for (int tries = 0; tries < 5; tries++)
        {
            if (Village.DanLang.FirstOrDefault(p => p.Loai == id) is not { } person || _sim.IsHome(person)) return false;
            if (FaceTile(Main, person.O) && _sim.PeekInteract() is { } hint && hint.VillagerId == id) return true;
        }
        return false;
    }

    /// <summary>Ô đứng khi vừa bước sang vùng kia.</summary>
    private Tile Entrance(string region) => data.BanDo[Here.BanDo].LoiDi.First(way => way.Vung == region).Toi;

    private bool Go(string region, Tile goal)
    {
        if (Here.VungId != region)
        {
            Go(Here.VungId, data.BanDo[Here.BanDo].LoiDi.First(way => way.Vung == region).O);
            if (Here.VungId != region) return false;
        }
        TrangThaiVung start = Here;
        IReadOnlyDictionary<Tile, int> left = Paths.DistancesFrom(goal, _sim.Map.IsWalkable);
        while (Here == start && Standing != goal)
        {
            if (!left.TryGetValue(Standing, out int distance)) return false;
            WalkTo(Paths.Neighbors(Standing).First(n => left.TryGetValue(n, out int d) && d < distance));
            for (int i = 0; i < (style.Detour - 1) * data.CanBang.BuocMoiGiay / data.CanBang.NguoiChoi.TocDo; i++) Step(default);
        }
        if (Here == start) WalkTo(goal);
        return true;
    }

    /// <summary>Đi thẳng tới tâm một ô kề, dừng giữa chừng nếu vừa sang vùng khác.</summary>
    private void WalkTo(Tile t)
    {
        double close = data.CanBang.NguoiChoi.TocDo / data.CanBang.BuocMoiGiay;
        for (TrangThaiVung start = Here; Here == start;)
        {
            double dx = t.X + 0.5 - _sim.State.NguoiChoi.X, dy = t.Y + 0.5 - _sim.State.NguoiChoi.Y;
            MoveInput move = new(Math.Abs(dx) < close ? 0 : Math.Sign(dx), Math.Abs(dy) < close ? 0 : Math.Sign(dy));
            if (move == default) return;
            Step(move);
        }
    }

    private void Step(MoveInput move)
    {
        _sim.Step(move);
        if (withCompanions) ReadEvents();
        _seconds += 1.0 / data.CanBang.BuocMoiGiay;
    }

    private void Think()
    {
        for (int i = 0; i < style.ThinkSeconds * data.CanBang.BuocMoiGiay; i++) Step(default);
    }

    private void Read() => _seconds += style.ReadSeconds;

    // ---- Sổ ghi ----

    private void ReadEvents()
    {
        foreach (IGameEvent e in _sim.DrainEvents())
        {
            if (e is CompanionStuck stuck) Problems.Add(stuck);
            if (e is CompanionDid { What: ActionDone done }) Did[done.ActionId] = Did.GetValueOrDefault(done.ActionId) + 1;
            if (e is VillagerArrived { VillagerId: var person }) News($"{person} về");
            if (e is VillageLevelUp { Level: var level }) News($"làng cấp {level}");
            if (e is BuildingChanged { BuildingId: var id } && Finished(Village).FirstOrDefault(c => c.Id == id) is { } built) News($"xong {built.Loai}");
        }
    }

    private void News(string what) => _news.Add(what);

    /// <summary>Chỉ lần đầu mới là chuyện mới.</summary>
    private bool See(string what)
    {
        if (_seen.Add(what)) News(what);
        return true;
    }

    private string Stock() => string.Join(" ", data.Mon.Keys.Where(m => _sim.InStock(m) > 0).Select(m => $"{m} {_sim.InStock(m)}")) + $", {_sim.State.Xu} xu";
}
