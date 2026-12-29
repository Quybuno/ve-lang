using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Số đo của một ngày chơi.</summary>
internal sealed class PersonaDay(int day)
{
    public int Day => day;

    /// <summary>Số giây thật cho từng kiểu: <c>đi</c>, <c>làm</c>, <c>nghĩ</c>, <c>đọc</c>, <c>dạo</c>, <c>bí</c>, <c>chờ</c>.</summary>
    public Dictionary<string, double> Seconds { get; } = [];
    public Dictionary<string, double> LostBecause { get; } = [];

    /// <summary>Lần bấm E không được gì. Có chữ <c>(im)</c> là game không nói vì sao.</summary>
    public Dictionary<string, int> Refused { get; } = [];
    public List<string> News { get; } = [];
    public double Tiles { get; set; }
    public int MenuLooks { get; set; }
    public ClockTime Bed { get; set; }
    public string BedWhy { get; set; } = "";
    public int Xu { get; set; }
    public int Goods { get; set; }
    public double Minutes => Seconds.Values.Sum() / 60;
    public double this[string kind] => Seconds.GetValueOrDefault(kind);
}

/// <summary>
/// Máy chơi thử đóng vai một người chưa biết game: chỉ biết món nào kiếm ở đâu khi đã thử, đã nghe ai nói hoặc đã đọc mô tả
/// trên màn hình. Không biết thì đi bấm thử thứ chưa bấm, hỏi bà Tơ, rồi nản mà đi ngủ. Đây là suy đoán về người chơi, không
/// thay được người thật.
/// </summary>
internal sealed class PersonaPlayer : RobotPlayer
{
    private const string Walk = "đi", Work = "làm", Thinking = "nghĩ", Reading = "đọc", Strolling = "dạo", Lost = "bí", Waiting = "chờ";
    private const string Ruin = "nen_hoang", Boat = "thuyen", Neighbors = "nha_trong_va_chuong", Yard = "san_phoi", RainSaved = "mua_khoi_tuoi", NextDay = "de_qua_dem";
    private const int SeedLot = 5, MostStrolls = 20;

    /// <summary>Nghe câu này của bà Tơ thì biết thêm những gì.</summary>
    private static readonly Dictionary<string, string[]> LineFacts = new()
    {
        ["moi_ve"] = ["cay_go", "co_tranh"], ["thuyen"] = [Boat, "bai_song"], ["cay_lua"] = [Boat, Yard], ["mua"] = ["bai_song", "bo_dat_set", RainSaved],
        ["co_may"] = [Neighbors], ["gieng"] = [Ruin], ["cong_lang"] = [Boat], ["nen_hoang"] = [Ruin],
    };

    /// <summary>Đọc mô tả trong bảng dựng nhà thì biết thêm những gì.</summary>
    private static readonly Dictionary<string, string[]> MenuFacts = new() { ["chuong_ga"] = [Neighbors], ["cong_lang"] = [Boat], [Yard] = [Yard] };

    private readonly Persona _who;
    private readonly Random _random;
    private readonly HashSet<string> _knows = [], _tried = [], _seen = [], _greeted = [], _avoid = [];
    private readonly Dictionary<string, double> _taste;
    private PersonaDay _day = new(0);
    private string _kind = Work, _last = "", _plan = "";
    private bool _traded, _forgotWater, _strayWater;
    private double _lostToday;
    private int _strolls;

    public PersonaPlayer(GameData data, Persona who, int seed) : base(data, who.Detour, withCompanions: false)
    {
        (_who, _random) = (who, new Random(seed));
        _taste = data.CanBang.DungDuoc.ToDictionary(id => id, _ => _random.NextDouble());
    }

    /// <summary>Ghi lại từng phím để chiếu lại trong game, null là không ghi.</summary>
    public PlayTrace? Trace { get; init; }

    public List<PersonaDay> Play(int days)
    {
        List<PersonaDay> log = [];
        for (int i = 0; i < days; i++) log.Add(PlayDay());
        return log;
    }

    private PersonaDay PlayDay()
    {
        _day = new PersonaDay(_sim.State.Ngay);
        (_traded, _strayWater, _strolls, _lostToday, _forgotWater) = (false, false, 0, 0, _random.NextDouble() < _who.Forget);
        _greeted.Clear();
        _avoid.Clear();
        ReadEvents();
        if (_sim.IsRaining) News("mưa");
        if (_sim.BoatIsHere) News("thuyền ghé");
        if (Owned("thoc") > 0) See("mẻ thóc đầu tiên");

        _day.BedWhy = "tới giờ ngủ";
        while (Now.Minutes < _who.BedHour * 60)
        {
            if (!EmptyHand() && !EatWhenHungry() && !DoSomething() && !BeLost()) break;
            Spend(Thinking, _who.Think * (0.5 + _random.NextDouble()));
        }
        _kind = Walk;
        Go(Main, HomeDoor());
        (_day.Bed, _day.Xu, _day.Goods) = (Now, _sim.State.Xu, _data.Mon.Keys.Sum(_sim.InStock));
        ReadEvents();
        Say($"Đi ngủ, {_day.BedWhy}");
        Execute(new Sleep());
        return _day;
    }

    // ---- Chọn việc ----

    /// <summary>Bốc một việc theo sở thích; đang làm việc gì thì hay làm tiếp việc đó.</summary>
    private bool DoSomething()
    {
        List<(string Name, double Weight, Func<bool> Try)> choices =
        [
            ("Mang đồ cũ cho bà Tơ", 8, ShowRelic),
            ("Gặt", 2 + 6 * _who.Farm, Harvest),
            ("Gieo hạt", 1 + 5 * _who.Farm, Sow),
            ("Tưới ruộng", 0.5 + 4 * _who.Farm, Water),
            ("Cho gà ăn", 1 + 3 * _who.Farm, Feed),
            ("Dựng nhà", 2 + 8 * _who.Build, Place),
            ("Ra thuyền buôn", 5, Trade),
            ("Gom hàng rơi", 1 + 4 * _who.Tidy + 2 * _who.Build, Haul),
            ("Kiếm vật liệu", 1 + 4 * _who.Build, Gather),
            ("Dọn nền hoang", 0.3 + 4 * _who.Explore, () => Dig(null)),
            ("Trò chuyện", 0.2 + 3 * _who.Social, Greet),
            ("Bấm thử thứ lạ", 2 * _who.Explore * _who.Explore, TryNewThing),
            ("Đi dạo", 1.5 * _who.Stroll, Stroll),
        ];
        while (choices.Count > 0)
        {
            double roll = _random.NextDouble() * choices.Sum(Weight);
            int pick = choices.FindIndex(c => (roll -= Weight(c)) <= 0);
            (string name, _, Func<bool> attempt) = choices[Math.Max(pick, 0)];
            choices.RemoveAt(Math.Max(pick, 0));
            _kind = Walk;
            if (!attempt()) continue;
            if (_last != name) Say(name);
            _last = name;
            return true;
        }
        return false;

        double Weight((string Name, double Weight, Func<bool> Try) c) => c.Weight * (c.Name == _last ? 5 : 1);
    }

    /// <summary>
    /// Không còn việc nào mình biết làm. Còn thứ chưa hiểu thì là bí: nhìn quanh, bấm thử, hỏi bà Tơ. Hiểu cả rồi, chỉ chờ cây lớn,
    /// chờ nhà cao thì đi ngủ.
    /// </summary>
    /// <returns>Sai là đi ngủ.</returns>
    private bool BeLost()
    {
        string? puzzle = Puzzle();
        if (puzzle == null)
        {
            Spend(Waiting, 4);
            _day.BedWhy = "hết việc";
            return false;
        }
        double before = _seconds;
        Say($"Bí: {puzzle}");
        Spend(Lost, 6 + 4 * _random.NextDouble());
        _kind = Lost;
        bool found = TryNewThing() || AskAround();
        double lost = _seconds - before;
        _lostToday += lost;
        _day.LostBecause[puzzle] = _day.LostBecause.GetValueOrDefault(puzzle) + lost;
        if (found && _lostToday < _who.Patience) return true;
        if (!_avoid.Contains(_plan) && _plan != "" && _lostToday < _who.Patience)
        {
            _avoid.Add(_plan);
            _plan = "";
            return true;
        }
        _day.BedWhy = $"nản vì {puzzle}";
        return false;
    }

    /// <summary>Điều đang muốn mà không biết cách, null nếu mọi thứ đã rõ và chỉ phải chờ.</summary>
    private string? Puzzle()
    {
        if (_plan != "" && MissingFor(_plan).Keys.FirstOrDefault(item => !KnowsSource(item)) is { } item) return $"không biết kiếm {item} ở đâu";
        if (_sim.BoatIsHere && !_traded && !_knows.Contains("bai_song")) return "không biết bến sông ở đâu";
        bool emptyHouse = Finished(Village).Any(c => _data.CongTrinh[c.Loai].Nguoi != null && Village.DanLang.All(p => p.Nha != c.Id));
        if (_sim.NextLevel is { Households: > 0 } && emptyHouse && !_knows.Contains(Neighbors) && !HasOrBuilds("chuong_ga")) return "nhà trống mà không ai dọn về";
        return null;
    }

    // ---- Từng việc ----

    private bool EmptyHand()
    {
        if (Hand is not { } hand) return false;
        _kind = Walk;
        if (hand.So < _sim.CarryLimit && _random.NextDouble() < 0.3 + _who.Tidy
            && Piles(Here).Where(d => d.Mon == hand.Mon && Distance(d.O) <= 6).OrderBy(d => Distance(d.O)).ToArray().Any(d => Do(RuleIds.Nhat, Here.VungId, d.O))) return true;
        if (_data.Mon[hand.Mon].Loai == RuleIds.DoUot)
        {
            if (Yards().SelectMany(c => _data.CongTrinh[c.Loai].FootprintAt(c.O)).Any(t => Do(RuleIds.Phoi, Main, t))) return true;
            if (_knows.Add(Yard) && Village.CongTrinh.FirstOrDefault(c => c.Ton != null) is { } store) Press(Main, _data.CongTrinh[store.Loai].DoorAt(store.O), "cất lúa tươi vào kho");
            return Execute(new PutDown()) == Result.OK;
        }
        // Người không đọc mô tả thì cứ ra kho gần nhất, dù kho đó không nhận món này.
        TrangThaiCongTrinh nearest = Finished(Village).Where(c => c.Ton != null).OrderBy(c => Distance(c.O)).First();
        if (_random.NextDouble() > _who.Listens && !Storages(hand.Mon).Contains(nearest)) Press(Main, _data.CongTrinh[nearest.Loai].DoorAt(nearest.O), $"cất {hand.Mon} vào {nearest.Loai}");
        if (Storages(hand.Mon).OrderBy(c => Distance(c.O)).ToArray().Any(c => Do(RuleIds.CatKho, Main, _data.CongTrinh[c.Loai].DoorAt(c.O)))) return true;
        News("kho đầy");
        return Execute(new PutDown()) == Result.OK;
    }

    private bool Haul()
    {
        foreach ((TrangThaiVung region, TrangThaiDong pile) in _sim.State.Vung.Where(Visited).SelectMany(v => Piles(v).Select(d => (v, d)))
            .Where(p => CanPutAway(p.d.Mon) && (p.v == Here || _data.Mon[p.d.Mon].Loai != RuleIds.DoNhe)).OrderBy(p => p.v != Here).ThenBy(p => Distance(p.d.O)).ToArray())
            if (Do(RuleIds.Nhat, region.VungId, pile.O)) return true;
        return false;
    }

    private bool Harvest() => Crops().Where(IsRipe).Any(c => Do(RuleIds.Gat, Main, c.O) && See($"gặt {c.Cay}"));

    private bool Water()
    {
        TrangThaiRuong[] dry = [.. Crops().Where(c => !IsRipe(c) && !_data.Cay[c.Cay].Ngap)];
        if (_sim.IsRaining)
        {
            // Lỡ không để ý tin báo mưa thì vẫn ra ruộng bấm tưới.
            if (dry.Length == 0 || _strayWater || _knows.Contains(RainSaved) || _random.NextDouble() < _who.Listens) return false;
            _strayWater = true;
            Press(Main, dry[0].O, "tưới ngày mưa");
            if (_random.NextDouble() < 0.5) _knows.Add(RainSaved);
            return true;
        }
        return !_forgotWater && dry.Any(c => !c.DaTuoi && Do(RuleIds.Tuoi, Main, c.O));
    }

    private bool Sow() => _data.Cay.Values.Any(crop => InBag(crop.Hat) > 0 && FreeFields(crop.Ngap).Any(t =>
        Execute(new SelectItem(crop.Hat)) == Result.OK && Do(RuleIds.Gieo, Main, t) && See($"gieo {crop.Id}")));

    private bool Feed()
    {
        TrangThaiCongTrinh[] hungry = [.. Finished(Village).Where(c => Village.VatNuoi.Any(a => a.Chuong == c.Id && !a.DaAn))];
        return hungry.Any(c => Do(RuleIds.ChoAn, Main, _data.CongTrinh[c.Loai].DoorAt(c.O)));
    }

    private bool Dig(string? item)
    {
        if (!_knows.Contains(Ruin)) return false;
        foreach (NenCoSan plot in Plots())
        {
            if (TopLayer(plot) is not { } layer || item != null && !layer.Ra.ContainsKey(item)) continue;
            if (IsResting(plot))
            {
                if (_knows.Contains(NextDay) || item != null) continue;
                _knows.Add(NextDay);
                return Press(Main, _data.NenHoang[plot.Loai].FootprintAt(plot.O).First(t => Paths.Neighbors(t).Any(_sim.Map.IsWalkable)), "dọn tiếp lớp dưới ngay hôm đó");
            }
            if (_data.NenHoang[plot.Loai].FootprintAt(plot.O).Any(t => Do(RuleIds.DonNen, Main, t))) return true;
        }
        return false;
    }

    private bool ShowRelic()
    {
        if (_sim.State.NguoiChoi.Tui.FirstOrDefault(s => Collector(s.Mon) != null) is not { } relic || !MeetPerson(Collector(relic.Mon)!)) return false;
        Read(12);
        return Execute(new GiveRelic(relic.Mon)) == Result.OK && See($"chuyện {relic.Mon}");
    }

    /// <summary>Mỗi ngày chào mỗi người một lần.</summary>
    private bool Greet()
    {
        if (Village.DanLang.FirstOrDefault(p => _data.DanLang[p.Loai].Loi != null && !_greeted.Contains(p.Loai)) is not { } person) return false;
        _greeted.Add(person.Loai);
        return Listen(person.Loai, _random.NextDouble() < _who.Social ? 2 : 1);
    }

    /// <summary>Đang bí thì ra hỏi bà Tơ, nghe hết mọi câu.</summary>
    private bool AskAround() => _data.DanLang.Values.Any(p => p.VeKhi == null && Listen(p.Id, 4));

    /// <returns>Có nghe được điều gì chưa biết không.</returns>
    private bool Listen(string person, int lines)
    {
        if (!MeetPerson(person) || _sim.TalkHere() is not { } talk) return false;
        if (talk.Tool is { } tool && Execute(new TakeTool(tool)) == Result.OK) See($"được {tool}");
        bool learned = false;
        foreach (string line in talk.Lines.Take(lines))
        {
            Read(6);
            // Chuyện chỉ kể trong vài ngày là chuyện mới; các câu khác nhắc việc nên không tính.
            if (_data.DanLang[person].Loi!.First(l => l.Id == line).Khi is { TuNgay: not null, DenNgay: not null } or { TuNgay: not null, Mua: true } or { ThanThiet: not null }) See($"nghe {line}");
            if (LineFacts.TryGetValue(line, out string[]? facts) && _random.NextDouble() < _who.Listens) learned |= Learn(facts);
        }
        return learned || _kind != Lost;
    }

    /// <summary>Có dự định thì xem đủ hàng chưa; chưa có thì mở bảng dựng nhà chọn món.</summary>
    private bool Place()
    {
        if (_plan == "" && !ChoosePlan()) return false;
        if (_sim.Missing(_plan).Count > 0) return false;
        if (Here.VungId != Main) Go(Main, HomeDoor());
        OpenMenu();
        TrangThaiCongTrinh store = Village.CongTrinh.First(c => c.Ton != null);
        TileSize map = _data.BanDo[Village.BanDo].KichThuoc;
        for (int tries = 0; tries < 400; tries++)
        {
            int reach = 6 + tries / 10;
            Tile site = new(Math.Clamp(store.O.X + _random.Next(-reach, reach + 1), 0, map.Cols - 1), Math.Clamp(store.O.Y + _random.Next(-reach, reach + 1), 0, map.Rows - 1));
            Result result = _sim.Check(new PlaceBuilding(_plan, site));
            if (result != Result.OK)
            {
                // Bóng đỏ hiện ngay khi rê chuột, nên chỉ mấy lần đầu là mất công.
                if (tries < 5) Refuse($"rê bóng {result}");
                continue;
            }
            Execute(new PlaceBuilding(_plan, site));
            News($"đặt {_plan}");
            _plan = "";
            return true;
        }
        _avoid.Add(_plan);
        _plan = "";
        return false;
    }

    private bool ChoosePlan()
    {
        string[] houses = [.. _data.CanBang.DungDuoc.Where(id => _data.CongTrinh[id].Nguoi != null)];
        bool firstHouse = houses.All(id => !HasOrBuilds(id));
        if (!firstHouse) OpenMenu();
        bool wantsPeople = _sim.NextLevel is { Households: > 0 };
        bool freeHouse = Village.CongTrinh.Any(c => _data.CongTrinh[c.Loai].Nguoi != null && Village.DanLang.All(p => p.Nha != c.Id));
        _plan = _data.CanBang.DungDuoc
            .Where(id => _data.CongTrinh[id].CapLang <= _sim.Level && !_avoid.Contains(id) && (houses.Contains(id) ? wantsPeople && !freeHouse : !HasOrBuilds(id)))
            .OrderByDescending(id => _taste[id]
                + (houses.Contains(id) ? firstHouse ? 10 : 1 : 0)
                + (_knows.Contains(Neighbors) && id == "chuong_ga" ? 1.5 : 0)
                + (_sim.NextLevel?.Buildings.ContainsKey(id) == true ? 1.2 * _who.Build : 0)
                + (id == Yard && _knows.Contains(Yard) && Owned("lua_tuoi") > 0 ? 2 : 0))
            .FirstOrDefault() ?? "";
        if (_plan != "") Say($"Định dựng {_plan}");
        // Bảng dựng nhà ghi luôn món thiếu kiếm ở đâu.
        if (_plan != "" && !firstHouse)
            foreach (string item in MissingFor(_plan).Keys)
                if (_random.NextDouble() < _who.Listens) Learn([.. SourcesOf(item)]);
        return _plan != "";
    }

    private void OpenMenu()
    {
        _day.MenuLooks++;
        Read(5);
        foreach ((string id, string[] facts) in MenuFacts)
            if (_random.NextDouble() < _who.Listens / 3) Learn(facts);
    }

    private bool Trade()
    {
        if (!_sim.BoatIsHere || _traded || !_knows.Contains("bai_song")) return false;
        (TrangThaiVung region, Tile pier) = _sim.State.Vung.Select(v => (v, _data.BanDo[v.BanDo].BenDo)).Where(p => p.BenDo != null).Select(p => (p.v, p.BenDo!.Value)).First();
        _traded = true;
        if (!Go(region.VungId, pier)) return false;
        Learn(Boat);
        Read(12);
        if (_plan == "") ChoosePlan();
        // Người đọc lướt có khi bán luôn cả hàng cần để dựng nhà.
        IReadOnlyDictionary<string, int> cost = _plan == "" ? new Dictionary<string, int>() : _data.CongTrinh[_plan].ChiPhi;
        bool careless = _random.NextDouble() > _who.Listens + 0.4;
        foreach (string item in _data.Thuyen.ThuMua.Keys)
        {
            int keep = careless ? 0 : cost.GetValueOrDefault(item) + (item == "ngo" ? 20 : 0);
            int lots = Math.Max(0, _sim.InStock(item) - Math.Max(keep, _sim.KeepOf(item))) / _data.Thuyen.LoThuMua;
            if (lots > 0 && Execute(new SellGoods(item, lots * _data.Thuyen.LoThuMua)) == Result.OK) See("bán hàng");
        }
        foreach (string item in cost.Keys)
            while (_data.Thuyen.Ban.ContainsKey(item) && _sim.InStock(item) < cost[item] && Execute(new BuyItem(item, _data.Thuyen.LotOf(_data.Mon[item]))) == Result.OK) See($"mua {item}");
        foreach (Cay crop in _data.Cay.Values.OrderByDescending(c => c.Ngap))
            while (InBag(crop.Hat) + SeedLot <= FreeFields(crop.Ngap).Count() && _random.NextDouble() < 0.5 + _who.Farm && Execute(new BuyItem(crop.Hat, _data.Thuyen.LoBan)) == Result.OK) See($"mua {crop.Hat}");
        foreach (string animal in _data.Thuyen.BanVatNuoi.Keys)
            while (_random.NextDouble() < 0.3 + _who.Farm && Execute(new BuyAnimal(animal)) == Result.OK) See($"mua {animal}");
        return true;
    }

    private bool Gather()
    {
        if (_plan == "" && !ChoosePlan()) return false;
        foreach (string item in MissingFor(_plan).Keys)
        {
            foreach (TaiNguyen resource in _data.TaiNguyen.Values.Where(r => r.Ra.ContainsKey(item) && _knows.Contains(r.Id)))
                foreach (TrangThaiVung region in _sim.State.Vung.Where(v => _knows.Contains(v.VungId) || Visited(v)).OrderBy(v => v != Here))
                    if (Nearest(region, resource).Any(t => Do(resource.Viec, region.VungId, t))) return true;
            if (Dig(item)) return true;
        }
        return false;
    }

    private bool Stroll()
    {
        // Ai cũng chỉ dạo tới mức mình thích; người không thích thì hết việc là đi ngủ.
        if (_strolls >= MostStrolls * _who.Stroll) return false;
        _strolls++;
        _kind = Strolling;
        Tile[] around = [.. Paths.DistancesFrom(Standing, _sim.Map.IsWalkable).Where(d => d.Value is > 4 and < 18).Select(d => d.Key).OrderBy(t => t.Y).ThenBy(t => t.X)];
        if (around.Length > 0) Go(Here.VungId, around[_random.Next(around.Length)]);
        Spend(Strolling, 5 + 10 * _random.NextDouble());
        return true;
    }

    /// <summary>Bấm thử một thứ thấy trên màn hình mà chưa bấm bao giờ, hoặc đi thử một lối chưa đi.</summary>
    private bool TryNewThing()
    {
        (string Key, Tile Tile)[] things = [.. ThingsInSight().Where(t => !_tried.Contains(t.Key))];
        if (things.Length == 0) return false;
        (string key, Tile tile) = things[_random.Next(things.Length)];
        _tried.Add(key);
        Say($"Bấm thử {key}");
        if (_data.BanDo.Values.FirstOrDefault(m => m.VungId == key) is { } region)
        {
            Go(region.VungId, Entrance(region.VungId));
            See($"tới {region.VungId}");
        }
        else Press(Here.VungId, tile, $"bấm thử {key}");
        if (_data.TaiNguyen.ContainsKey(key) || key == Ruin || _data.BanDo.Values.Any(m => m.VungId == key)) Learn(key);
        return true;
    }

    private IEnumerable<(string Key, Tile Tile)> ThingsInSight()
    {
        BanDo map = _data.BanDo[Here.BanDo];
        foreach (LoiDi way in map.LoiDi.Where(way => CanReach(way.Vung))) yield return (way.Vung, way.O);
        foreach (TaiNguyen resource in _data.TaiNguyen.Values)
            foreach (Tile t in Nearest(Here, resource).Take(1)) yield return (resource.Id, t);
        foreach (ODat ground in _data.ODat.Values.Where(o => !o.Di))
            foreach (Tile t in map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => _data.GroundOf(map.Nen[t.Y][t.X]) == ground && Paths.Neighbors(t).Any(_sim.Map.IsWalkable)).OrderBy(Distance).Take(1))
                yield return (ground.Id, t);
        if (Here.VungId == Main)
            foreach (NenCoSan plot in Plots().Where(p => TopLayer(p) != null).OrderBy(p => Distance(p.O)).Take(1))
                yield return (Ruin, _data.NenHoang[plot.Loai].FootprintAt(plot.O).First(t => Paths.Neighbors(t).Any(_sim.Map.IsWalkable)));
        foreach (TrangThaiCongTrinh building in Finished(Here).Where(c => !_data.CongTrinh[c.Loai].ChoNgu && !_data.CongTrinh[c.Loai].DiQua))
            if (_data.CongTrinh[building.Loai].Cua != null) yield return (building.Loai, _data.CongTrinh[building.Loai].DoorAt(building.O));
        if (map.BenDo is { } pier) yield return ("ben_do", pier);
    }

    // ---- Biết gì, thiếu gì ----

    private bool Visited(TrangThaiVung region) => region == Here || region == Village || _tried.Contains(region.VungId) || _knows.Contains(region.VungId);
    private bool HasOrBuilds(string id) => Village.CongTrinh.Any(c => c.Loai == id);
    private int Owned(string item) => _sim.State.Total(item);
    private Dictionary<string, int> MissingFor(string id) =>
        _data.CongTrinh[id].ChiPhi.Where(c => Owned(c.Key) < c.Value).ToDictionary(c => c.Key, c => c.Value - Owned(c.Key));

    private IEnumerable<string> SourcesOf(string item) =>
    [
        .. _data.TaiNguyen.Values.Where(r => r.Ra.ContainsKey(item)).SelectMany(r => (string[])[r.Id, .. _data.BanDo.Values.Where(m => m.Nen.Any(row => row.Contains(r.KyHieu))).Select(m => m.VungId)]),
        .. _data.Thuyen.Ban.ContainsKey(item) ? (string[])[Boat] : [],
        .. item == "da" ? (string[])[Ruin] : [],
    ];

    private bool KnowsSource(string item) => _data.TaiNguyen.Values.Any(r => r.Ra.ContainsKey(item) && _knows.Contains(r.Id))
        || _data.Thuyen.Ban.ContainsKey(item) && _knows.Contains(Boat)
        || _knows.Contains(Ruin) && _data.NenHoang.Values.Any(n => n.Lop.Any(l => l.Ra.ContainsKey(item))) && item != "dat_set";

    private IReadOnlyList<NenCoSan> Plots() => _data.BanDo[Village.BanDo].NenHoang;
    private LopNen? TopLayer(NenCoSan plot) => _data.NenHoang[plot.Loai].Lop.ElementAtOrDefault(Village.NenHoang.FirstOrDefault(p => p.O == plot.O)?.Lop ?? 0);
    private bool IsResting(NenCoSan plot) => _data.NenHoang[plot.Loai].QuaDem && Village.NenHoang.Any(p => p.O == plot.O && p.NgayXongLop == _sim.State.Ngay);

    private bool Learn(params string[] facts)
    {
        bool learned = false;
        foreach (string fact in facts) learned |= _knows.Add(fact);
        return learned;
    }

    // ---- Ghi sổ ----

    /// <summary>Bấm E vào một ô dù không chắc có gì. Có việc thì làm, không thì ghi lại game có nói gì không.</summary>
    private bool Press(string region, Tile t, string what)
    {
        if (!FaceTile(region, t)) return false;
        Result result = Execute(new Interact());
        while (_sim.State.NguoiChoi.DangLam != null) Step(default);
        if (result == Result.KHONG_CO_GI && _sim.LookingAt() == null) Refuse($"{what} (im)");
        else if (result is not (Result.OK or Result.CHON_MON)) Refuse($"{what}: {result}");
        return true;
    }

    private void Refuse(string what) => _day.Refused[what] = _day.Refused.GetValueOrDefault(what) + 1;

    protected override Result Execute(ICommand command)
    {
        // Ngủ lỡ tay ở cửa nhà: game hỏi lại nên không tính.
        if (command is Interact && _sim.PeekInteract()?.ActionId == RuleIds.Ngu) return Result.CHON_MON;
        Result result = base.Execute(command);
        if (result == Result.OK) Trace?.Command(command);
        return result;
    }

    protected override void Step(MoveInput move)
    {
        string kind = _sim.State.NguoiChoi.DangLam != null ? Work : _kind;
        double x = _sim.State.NguoiChoi.X, y = _sim.State.NguoiChoi.Y;
        base.Step(move);
        Trace?.Step(move);
        double second = 1.0 / _data.CanBang.BuocMoiGiay;
        _day.Seconds[kind] = _day[kind] + second;
        if (move != default) _day.Tiles += Math.Min(1, Math.Abs(_sim.State.NguoiChoi.X - x) + Math.Abs(_sim.State.NguoiChoi.Y - y));
    }

    private void Spend(string kind, double seconds)
    {
        string before = _kind;
        _kind = kind;
        Wait(seconds);
        _kind = before;
    }

    /// <summary>Đọc bảng, đọc lời thoại: giờ trong game dừng.</summary>
    private void Read(double seconds)
    {
        double spent = seconds * (0.3 + _who.Listens);
        _seconds += spent;
        _day.Seconds[Reading] = _day[Reading] + spent;
        Trace?.Pause(spent);
    }

    private void Say(string what) => Trace?.Say(what);
    private void News(string what) => _day.News.Add(what);

    private bool See(string what)
    {
        if (_seen.Add(what)) News(what);
        return true;
    }

    private void ReadEvents()
    {
        foreach (IGameEvent e in _sim.DrainEvents())
        {
            if (e is VillagerArrived { VillagerId: var person }) News($"{person} về");
            if (e is VillageLevelUp { Level: var level }) News($"làng cấp {level}");
            if (e is BuildingChanged { BuildingId: var id } && Finished(Village).FirstOrDefault(c => c.Id == id) is { } built) See($"xong {built.Loai} {built.Id}");
        }
    }
}
