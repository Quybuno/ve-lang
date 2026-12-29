using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>
/// Ba kiểm thử chung ở mục 5 của MILESTONE_1_PLAN.md trên cùng một ván bấm bừa 20 ngày: không lỗi, hàng không tự sinh
/// và không tự mất sau từng bước, lưu rồi nạp giữa chừng không làm ván chơi lệch đi. Đầu việc sau thêm chỗ để bấm vào
/// <see cref="PlacesToGo"/> và hàng sinh ra, tiêu thụ vào <see cref="Expect"/>.
/// </summary>
public class RandomPlayTests
{
    private const int Days = 20;

    private GameData _data = null!;
    private Random _random = null!;
    private Simulation _played = null!, _reloaded = null!;
    private readonly HashSet<Result> _results = [];
    private readonly Dictionary<string, int> _expected = [];
    private int _fed, _harvests, _eggs, _moves, _hauls;
    private int _gifts, _petted, _named, _fedByPeople, _talks, _relics, _putDowns;
    private readonly List<(CongThuc Recipe, int Batches)> _coming = [];
    private bool _sunny;
    private int _reloads, _batches, _fertilized, _crossings, _takes, _gathers, _regrown, _layers, _money, _trades, _drying, _dried, _fish, _tools;

    [Theory]
    [InlineData(1, 500, false)]
    [InlineData(5, 500, true)]
    [InlineData(3, 30, false)] // kho nhỏ để gặp cả lúc kho đầy
    public void Twenty_random_days_lose_nothing_and_survive_reloading(int seed, int capacity, bool twoRegions)
    {
        Dictionary<string, string> files = twoRegions ? TwoRegions.Files() : TestWorld.Files();
        const string storage = "data/cong_trinh/kho_moc1.json";
        files[storage] = files[storage].Replace("\"suc_chua\": 500", $"\"suc_chua\": {capacity}");
        const string house = "data/cong_trinh/nha_tranh.json"; // rẻ hơn, để người chơi vụng về này cũng dựng được vài căn
        files[house] = files[house].Replace("{\"go\": 60, \"rom\": 40}", "{\"go\": 10, \"rom\": 4}");
        if (twoRegions) // cùng ván này thử luôn mưa, tài nguyên mọc lại, nền hoang và thuyền buôn
        {
            TradeTests.AddBoat(files, "1, 3, 5, 7, 9, 11, 13");
            RuinTests.AddRuin(files, overnight: true);
            DryingTests.AddYard(files);
            WellTests.AddWell(files);
            PeopleTests.AddPeople(files);
            LevelThreeTests.AddWorkshop(files);
            files["data/dan_lang/ba_to.json"] = files["data/dan_lang/ba_to.json"].Replace("\"lich\"", "\"dap_le\": {\"gach_hoa\": {\"hat_ngo\": 12}}, \"lich\"");
            files[TwoRegions.Village] = files[TwoRegions.Village].Replace("\"cong_trinh\": [", "\"cong_trinh\": [{\"loai\": \"nha_tranh\", \"o\": [1, 3]}, {\"loai\": \"nha_tranh\", \"o\": [6, 3]}, {\"loai\": \"san_phoi\", \"o\": [20, 18]},");   // có sẵn hai nhà trống và sân phơi, để dân về sớm và lúa có chỗ phơi
            files["data/cay/ngo.json"] = files["data/cay/ngo.json"].Replace("\"ngo\": 3", "\"ngo\": 3, \"lua_tuoi\": 4");   // để có thứ mà phơi
            files["data/thoi_tiet.json"] = files["data/thoi_tiet.json"].Replace("{}", "{\"xuan\": [2, 6, 9, 12]}");
            files["data/tai_nguyen.json"] = files["data/tai_nguyen.json"].Replace("{\"go\": 10}}", "{\"go\": 10}, \"moc_lai\": {\"so_dem\": 3}}")
                .Replace("{\"rom\": 2}}", "{\"rom\": 2}, \"moc_lai\": {\"sau_mua\": true}}")
                .Replace("\n]", ",\n{\"ky_hieu\": \"o\", \"id\": \"cho_oc\", \"di\": true, \"nen\": \"co\", \"viec\": \"bat\", \"ra\": {\"trung\": 1}, \"moc_lai\": {\"so_dem\": 1, \"phan\": 0.4}, \"can_cong_cu\": \"gio\"}\n]");
            files["data/can_bang.json"] = files["data/can_bang.json"].Replace("\"phoi\": 0.4,", "\"phoi\": 0.4, \"bat\": 0.6,");
            files["data/ban_choi.json"] = files["data/ban_choi.json"].Replace("\"phoi\": 1,", "\"phoi\": 1, \"bat\": 1,");
            files["data/cong_cu.json"] = files["data/cong_cu.json"].Replace("\n]", ",\n{\"id\": \"gio\", \"co_san\": false}\n]");
            files["data/dan_lang/ba_to.json"] = files["data/dan_lang/ba_to.json"].Replace("\"lich\"", "\"tang\": [{\"cong_cu\": \"gio\", \"sau_ngay\": 2}], \"lich\"");
            files[TwoRegions.Riverside] = files[TwoRegions.Riverside].Replace("\"r.r.r.r.......\"", "\"r.r.r.r.oooooo\"");
        }
        _data = GameData.Load(files);
        if (twoRegions) Assert.True(_data.TaiNguyen.Values.All(t => t.MocLai != null) && _data.ThoiTiet.NgayMua.Count == 1);
        Assert.Equal(capacity, _data.CongTrinh["kho_moc1"].Kho!.SucChua);
        _random = new Random(seed);
        (_played, _reloaded) = (Simulation.NewGame(_data), Simulation.NewGame(_data));
        foreach (string item in _data.Mon.Keys) _expected[item] = _played.State.Total(item);

        while (_played.State.Ngay <= Days)
        {
            for (int turn = _random.Next(10, 40); turn > 0; turn--)
            {
                if (_played.State.NguoiChoi.Tay is { } hand && _random.Next(hand.Mon == "lua_tuoi" ? 60 : 20) == 0) Execute(new PutDown());   // lúa tươi thì thường mang ra sân phơi
                switch (_random.Next(8))
                {
                    case 0 or 1: HoldRandomKeys(); break;
                    case 2: Build(); break;
                    default: WorkSomewhere(); break;
                }
                SaveAndReload();
            }
            int before = Gathered();
            Execute(new Sleep());
            if (Gathered() < before) _regrown++;
            CheckNothingIsBuried();
        }
        SaveAndReload();

        // Ván bấm bừa phải thật sự chạm tới mọi thứ, nếu không thì kiểm thử này không nói lên điều gì.
        GameState state = _played.State;
        Assert.True(_gathers > 15, $"Chỉ chặt, cắt {_gathers} lần.");
        if (twoRegions) Assert.True(_crossings >= 15 && _regrown > 3 && _layers == 2 && _trades > 5 && _dried > 10, $"Sang vùng bên {_crossings} lần, {_regrown} đêm có cây mọc lại, dọn {_layers} lớp nền, mua bán {_trades} lần, phơi {_dried} thóc.");
        if (twoRegions) Assert.True(_batches > 5 && _fertilized > 3, $"Xưởng làm {_batches} mẻ, bón phân {_fertilized} lần.");
        if (twoRegions) Assert.True(_talks > 3 && _relics == 1 && _fedByPeople > 5 && _played.CarryLimit == 20, $"Trò chuyện {_talks} lần, đưa {_relics} món đồ cũ, dân cho ăn {_fedByPeople} lần, sức gánh {_played.CarryLimit}.");
        Assert.True(_fish > 1 && _tools == (twoRegions ? 1 : 0), $"Câu {_fish} con, được tặng {_tools} công cụ.");
        Assert.True(_petted > 1 && _named > 0 && (!twoRegions || _gifts > 1), $"Vuốt ve {_petted} lần, đặt tên {_named} lần, tặng {_gifts} món.");
        Assert.True(_reloads > 100, $"Chỉ nạp lại {_reloads} lần.");
        Assert.Superset(new HashSet<Result> { Result.OK, Result.KHONG_CO_GI, Result.DANG_BAN }, _results);
        Assert.True(_takes > (capacity < 100 ? 1 : 5), $"Chỉ lấy hàng khỏi kho {_takes} lần.");
        Assert.True(_putDowns > 2, $"Chỉ đặt hàng xuống {_putDowns} lần.");
        Assert.True(_harvests > 3 && _eggs > 3, $"Chỉ gặt {_harvests} lần, có {_eggs} trứng.");
        Assert.True(new HashSet<Result> { Result.NGOAI_BAN_DO, Result.O_KHONG_XAY_DUOC, Result.VUONG }.IsSubsetOf(_results), $"Chỉ gặp {string.Join(", ", _results)}.");
        if (!twoRegions) Assert.Contains(Result.THIEU_VAT_LIEU, _results);   // hai vùng và cây mọc lại thì ít khi thiếu
        if (capacity < 100) Assert.Contains(Result.KHO_DAY, _results);
        else Assert.True(state.Vung.Sum(v => v.CongTrinh.Count) > 4 && _moves > 3, $"Có {state.Vung.Sum(v => v.CongTrinh.Count)} công trình, dời {_moves} lần.");
        Assert.True(_hauls > 20 || capacity < 100, $"Chỉ chở {_hauls} chuyến.");
    }

    private void HoldRandomKeys()
    {
        MoveInput move = new(_random.Next(-1, 2), _random.Next(-1, 2));
        for (int i = _random.Next(60); i > 0; i--) Step(move);
    }

    /// <summary>
    /// Đi tới cạnh một chỗ có việc, quay mặt vào rồi bấm E vài lần, có khi bấm lúc còn đang bận. Game hỏi lại trước khi
    /// ngủ, và người chơi này thường trả lời là chưa, nếu không thì ngày nào cũng quá ngắn.
    /// </summary>
    private void WorkSomewhere()
    {
        Tile[] places = [.. PlacesToGo()];
        Tile target = places[_random.Next(places.Length)];
        Tile[] sides = [target with { Y = target.Y + 1 }, target with { X = target.X - 1 }, target with { X = target.X + 1 }, target with { Y = target.Y - 1 }];
        if (sides.Select(PathTo).FirstOrDefault(p => p != null) is not { } path) return;

        TrangThaiVung region = _played.Region;
        foreach (Tile t in path)
            while (_played.Region == region && Toward(t) is var move && move != default) Step(move);
        if (_played.Region != region) return;
        Step(Toward(target));
        for (int i = _random.Next(1, 4); i > 0; i--)
        {
            if (_played.PeekInteract()?.ActionId == RuleIds.LayHang)
            {
                Execute(new SetKeep(_data.Mon.Keys.ElementAt(_random.Next(_data.Mon.Count)), _random.Next(-1, 6)));
                Execute(new TakeGoods(_data.Mon.Keys.ElementAt(_random.Next(_data.Mon.Count))));
            }
            else if (_played.PeekInteract()?.ActionId == RuleIds.MuaBan) Trade();
            else if (_played.State.NguoiChoi.CauCa != null)
            {
                if (_random.Next(4) > 0) while (_played.State.NguoiChoi.CauCa?.IsBiting() == false) Step(default);
                SaveAndReload();   // có khi đúng lúc phao đang chìm
                Execute(new Interact());
                if (_random.Next(3) > 0) i++;   // đã ngồi câu thì thường câu thêm
                continue;
            }
            else if (_played.TalkHere() is { } talk)
            {
                _talks++;
                Execute(new TakeTool(talk.Tool ?? "gio"));
                Execute(new GiveRelic(talk.Relic ?? "hat_ngo"));
                Execute(new GiveGift(talk.Gift ?? "go"));
            }
            else if (_played.PeekInteract()?.Animal is { } animal)
            {
                Execute(new Interact());
                Execute(new NameAnimal(animal.Id, _random.Next(3) == 0 ? "" : "Mơ"));
            }
            else if (_played.PeekInteract()?.ActionId != RuleIds.Ngu || _random.Next(10) == 0) Execute(new Interact());
            for (int wait = _random.Next(100); wait > 0; wait--) Step(default);
        }
    }

    /// <summary>Mua bán bừa vài lần, kể cả món thuyền không mua và số lượng vô lý.</summary>
    private void Trade()
    {
        for (int i = _random.Next(4, 12); i > 0; i--)
        {
            string item = _data.Mon.Keys.ElementAt(_random.Next(_data.Mon.Count));
            Execute(_random.Next(4) switch { 0 => new BuyAnimal("ga"), 1 => new BuyItem(item, _random.Next(-2, 8)), _ => new SellGoods(item, _random.Next(-2, 8)) });
        }
    }

    /// <summary>Đặt hoặc dời nhà tới một chỗ bất kỳ, kể cả chỗ không hợp lệ. Có khi rê bóng vài chỗ để tìm chỗ được.</summary>
    private void Build()
    {
        TrangThaiCongTrinh[] movable = [.. _played.Region.CongTrinh.Where(c => _data.CanBang.DungDuoc.Contains(c.Loai))];
        int? moved = movable.Length > 0 && _random.Next(2) == 0 ? movable[_random.Next(movable.Length)].Id : null;
        string def = _data.CanBang.DungDuoc[_random.Next(_data.CanBang.DungDuoc.Count)];
        ICommand command;
        int tries = _random.Next(2) == 0 ? 1 : 20;
        do
        {
            Tile origin = new(_random.Next(-1, _played.Map.Cols), _random.Next(-1, _played.Map.Rows));
            command = moved is { } id ? new MoveBuilding(id, origin) : new PlaceBuilding(def, origin);
        }
        while (--tries > 0 && _played.Check(command) != Result.OK);
        Execute(command);
    }

    private IEnumerable<Tile> PlacesToGo()
    {
        VillageMap map = _played.Map;
        for (int y = 0; y < map.Rows; y++)
            for (int x = 0; x < map.Cols; x++)
                if (map.ResourceAt(new Tile(x, y)) != null || map.GroundAt(new Tile(x, y)).Gieo) yield return new Tile(x, y);
        foreach (Tile t in new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0)))
            if ((t.X + t.Y) % 3 == 0 && map.GroundAt(t).Cau && Paths.Neighbors(t).Any(map.IsWalkable)) yield return t;
        if (_played.BoatIsHere && _data.BanDo[_played.Region.BanDo].BenDo is { } pier)
            for (int weight = 45; weight > 0; weight--) yield return pier with { Y = pier.Y + 1 };   // đứng ở bến, nhìn ra sông
        foreach (Tile t in map.Ruins.SelectMany(r => r.Def.FootprintAt(r.O))) yield return t;
        // Đường đi không tránh lối sang vùng khác, nên thỉnh thoảng còn bước nhầm qua đó.
        foreach (LoiDi way in _data.BanDo[_played.Region.BanDo].LoiDi)
            for (int weight = 9; weight > 0; weight--) yield return way.O with { Y = way.O.Y == 0 ? -1 : way.O.Y + 1 };
        foreach (Tile t in _played.Region.VatNuoi.Select(_played.PlaceOf).OfType<Tile>())
            for (int weight = 3; weight > 0; weight--) yield return t;
        foreach (TrangThaiDong pile in _played.Region.Dong) yield return pile.O;
        foreach (TrangThaiDanLang v in _played.Region.DanLang)
            for (int weight = _data.DanLang[v.Loai].NhanDoCu?.Any(r => _played.State.NguoiChoi.Tui.Any(s => s.Mon == r)) == true ? 20 : 3; weight > 0; weight--) yield return v.O;
        foreach (Tile t in Yards(_played.Region).SelectMany(c => _data.CongTrinh[c.Loai].FootprintAt(c.O)))
            for (int weight = _played.State.NguoiChoi.Tay?.Mon == "lua_tuoi" ? 5 : 0; weight > 0; weight--) yield return t;
        foreach (TrangThaiCongTrinh c in _played.Region.CongTrinh)
            for (int weight = c.Ton != null && _played.State.NguoiChoi.Tay != null ? 15 : _data.CongTrinh[c.Loai].Nuoi != null ? 8 : c.Ton != null ? 5 : 2; weight > 0; weight--)
                yield return _data.CongTrinh[c.Loai].AccessAt(c.O);
    }

    private IEnumerable<TrangThaiCongTrinh> Yards(TrangThaiVung region) =>
        region.CongTrinh.Where(c => _data.CongTrinh[c.Loai] is { Phoi: not null } def && def.IsFinished(c.DemDaQua));

    /// <summary>Số hàng phải có: có sẵn lúc đầu, cộng mọi thứ sinh ra, trừ mọi thứ tiêu thụ, tính theo sự kiện.</summary>
    private void Expect(IGameEvent e)
    {
        BanDo map = _data.BanDo[_played.Region.BanDo];
        switch (e)
        {
            case ActionDone(RuleIds.Gat, _):
                Add(_data.Cay["ngo"].Ra, 1);
                _harvests++;
                break;
            case ActionDone(RuleIds.Gieo, _):
                _expected[_data.Cay["ngo"].Hat]--;
                break;
            case AnimalFed:
                Add(_data.VatNuoi["ga"].An, -1);
                _fed++;
                break;
            case WorkshopStarted(_, var product, var batches):
                CongThuc recipe = _data.CongTrinh.Values.SelectMany(c => c.CheBien?.CongThuc ?? []).First(r => r.Ra.ContainsKey(product));
                Add(recipe.Vao, -batches);
                _coming.Add((recipe, batches));
                _batches += batches;
                break;
            case ActionDone(RuleIds.BonPhan, _):
                _expected[_data.CanBang.PhanBon!]--;
                _fertilized++;
                break;
            case ActionDone(var action, var t) when !RuleIds.TimedActions.Contains(action):
                _gathers++;
                Add(_data.TaiNguyen.Values.First(r => r.KyHieu == map.Nen[t.Y][t.X]).Ra, 1);
                break;
            case RuinLayerCleared(var origin, var layer, var relic):
                NenHoang ruin = _data.NenHoang[map.NenHoang.First(n => n.O == origin).Loai];
                Assert.Equal(relic != null, layer == ruin.Lop.Count - 1);
                Add(ruin.Lop[layer].Ra, 1);
                if (relic != null) _expected[relic]++;
                _layers++;
                break;
            case HaulDelivered: _hauls++; break;
            case FishCaught(var fish, _) caught:
                _expected[fish] += caught.Leader ? 2 : 1;
                _fish++;
                break;
            case ToolGiven: _tools++; break;
            case AnimalPetted: _petted++; break;
            case RegionEntered: _crossings++; break;
            case DayStarted:
                Add(_data.VatNuoi["ga"].Ra, _fed);
                _eggs += _fed;
                _fed = 0;
                foreach ((CongThuc made, int times) in _coming) Add(made.Ra, times);
                _coming.Clear();
                int dried = _expected.GetValueOrDefault("lua_tuoi") - _played.State.Total("lua_tuoi");
                if (dried < _drying || (!_sunny && dried > 0)) Assert.Fail($"Khô {dried} lúa, trên sân có {_drying}, {(_sunny ? "nắng" : "mưa")}.");
                if (dried == 0) break;
                (_expected["lua_tuoi"], _expected["thoc"]) = (_expected["lua_tuoi"] - dried, _expected["thoc"] + dried);
                _dried += dried;
                break;
        }

        void Add(IReadOnlyDictionary<string, int> goods, int times)
        {
            foreach ((string item, int amount) in goods) _expected[item] += amount * times;
        }
    }

    private void CheckGoods()
    {
        GameState state = _played.State;
        IReadOnlyList<IGameEvent> events = _played.DrainEvents(), same = _reloaded.DrainEvents();
        if (events.Count + same.Count > 0) Assert.Equal(events, same);
        foreach (IGameEvent e in events) Expect(e);
        if (!events.Any(e => e is ActionDone(RuleIds.ChoAn, _))) _fedByPeople += events.Count(e => e is AnimalFed);
        foreach (string item in _data.Mon.Keys)
            if (state.Total(item) is var total && total != _expected[item])
                Assert.Fail($"{item}: phải có {_expected[item]}, đang có {total}; ngày {state.Ngay}, bước {state.BuocTrongNgay}.");
        if (state.Xu != _money || _money < 0) Assert.Fail($"Phải có {_money} xu, đang có {state.Xu}.");
        if (state.NguoiChoi.Tay is { } hand && (hand.So < 1 || hand.So > _played.CarryLimit)) Assert.Fail($"Tay cầm {state.NguoiChoi.Tay}.");
        foreach (TrangThaiVung region in state.Vung) CheckGoods(region);
    }

    private void CheckGoods(TrangThaiVung state)
    {
        if (state.Dong.Any(d => d.So <= 0)) Assert.Fail("Có đống hàng rỗng.");
        ViecCho[] jobs = [.. state.DanLang.Where(v => v.Viec != null).Select(v => v.Viec!)];
        foreach (TrangThaiCongTrinh c in state.CongTrinh)
            if (c.Ton is { } stock && (stock.Values.Any(n => n < 0)
                || stock.Values.Sum() + jobs.Where(j => j.Kho == c.Id).Sum(j => j.OnShoulder() + j.ToPickUp()) > _data.CongTrinh[c.Loai].Kho!.SucChua))
                Assert.Fail($"Kho {c.Id} sai: {string.Join(", ", stock)}; đang chở {string.Join(", ", jobs)}.");
        foreach (ViecCho job in jobs)
            if (job.OnShoulder() + job.ToPickUp() is < 1 or > 10 || job.Stops().Any(s => s.So < 1 || !(state.Dong.FirstOrDefault(d => d.Id == s.Dong)?.So >= jobs.SelectMany(j => j.Stops()).Where(o => o.Dong == s.Dong).Sum(o => o.So))))
                Assert.Fail($"Việc chở sai: {job}.");
    }

    private void Step(MoveInput move)
    {
        _played.Step(move);
        _reloaded.Step(move);
        CheckGoods();
    }

    private void Execute(ICommand command)
    {
        // Lúa đang nằm trên sân phơi đã xong, và hôm nay nắng: nếu lệnh này là đi ngủ thì sáng ra thành thóc,
        // cùng phần dân làng kịp gánh ra sân trong lúc còn lại của ngày.
        _sunny = !_played.IsRaining;
        _drying = _played.IsRaining ? 0 : _played.State.Vung.Sum(v => v.Dong.Where(d => d.Mon == "lua_tuoi" && Yards(v).Any(c => _data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(d.O))).Sum(d => d.So));
        Result result = _played.Execute(command);
        Assert.Equal(result, _reloaded.Execute(command));
        _results.Add(result);
        if (result == Result.OK && command is MoveBuilding) _moves++;
        if (result == Result.OK && command is TakeGoods) _takes++;
        if (result == Result.OK && command is PutDown) _putDowns++;
        if (result == Result.OK && command is NameAnimal) _named++;
        if (result == Result.OK && command is GiveGift given)
        {
            _gifts++;
            _expected[given.ItemId]--;
        }
        if (result == Result.OK && command is GiveRelic relic)
        {
            _relics++;
            _expected[relic.ItemId]--;
            foreach ((string gift, int amount) in _data.DanLang["ba_to"].DapLe![relic.ItemId]) _expected[gift] += amount;
        }
        if (result == Result.OK && command is SellGoods or BuyItem or BuyAnimal)
        {
            _trades++;
            (string item, int amount, int money) = command switch
            {
                SellGoods c => (c.ItemId, -c.Amount, c.Amount * _data.Thuyen.ThuMua[c.ItemId]),
                BuyItem c => (c.ItemId, c.Amount, -c.Amount * _data.Thuyen.Ban[c.ItemId]),
                BuyAnimal c => ("ngo", 0, -_data.Thuyen.BanVatNuoi[c.AnimalId]),
                _ => throw new InvalidOperationException(),
            };
            _expected[item] += amount;
            _money += money;
        }
        if (result == Result.OK && command is PlaceBuilding place)
            foreach ((string item, int amount) in _data.CongTrinh[place.DefId].ChiPhi) _expected[item] -= amount;
        CheckGoods();
    }

    private int Gathered() => _played.State.Vung.Sum(v => v.DaLay.Count);

    /// <summary>Cây mọc lại không đè lên nhà, hàng, người; mọi cửa nhà và lối đi vẫn đứng vào được.</summary>
    private void CheckNothingIsBuried()
    {
        StateCheck.Run(_data, _played.State);
        foreach (TrangThaiVung region in _played.State.Vung)
        {
            VillageMap map = new(_data, _played.State, region);
            Assert.All(region.CongTrinh.SelectMany(c => _data.CongTrinh[c.Loai].FootprintAt(c.O)).Concat(region.Dong.Select(d => d.O)), t => Assert.Null(map.ResourceAt(t)));
            Assert.All(region.CongTrinh.Select(c => _data.CongTrinh[c.Loai].AccessAt(c.O)).Concat(region.DanLang.Select(v => v.O)), t => Assert.True(map.IsWalkable(t)));
        }
    }

    private void SaveAndReload()
    {
        string json = GameStateJson.ToJson(_reloaded.State);
        Assert.Equal(GameStateJson.ToJson(_played.State), json);
        _reloaded = new Simulation(_data, GameStateJson.FromJson(json));
        _reloads++;
    }

    /// <summary>Phím cần giữ để tới giữa một ô, <c>default</c> khi đã tới nơi.</summary>
    private MoveInput Toward(Tile t)
    {
        double close = 0.51 * _data.CanBang.NguoiChoi.TocDo / _data.CanBang.BuocMoiGiay;
        TrangThaiNguoiChoi player = _played.State.NguoiChoi;
        double dx = t.X + 0.5 - player.X, dy = t.Y + 0.5 - player.Y;
        return new MoveInput(Math.Abs(dx) > close ? Math.Sign(dx) : 0, Math.Abs(dy) > close ? Math.Sign(dy) : 0);
    }

    /// <summary>Đường ngắn nhất bốn hướng từ ô đang đứng, kể cả ô đó; null nếu không tới được.</summary>
    private List<Tile>? PathTo(Tile goal)
    {
        Tile start = new((int)Math.Floor(_played.State.NguoiChoi.X), (int)Math.Floor(_played.State.NguoiChoi.Y));
        Dictionary<Tile, Tile> next = new() { [goal] = goal };
        Queue<Tile> queue = new(next.Keys);
        if (!_played.Map.IsWalkable(goal)) return null;
        while (!next.ContainsKey(start) && queue.TryDequeue(out Tile t))
            foreach (Tile n in (Tile[])[t with { Y = t.Y - 1 }, t with { X = t.X + 1 }, t with { Y = t.Y + 1 }, t with { X = t.X - 1 }])
                if (_played.Map.IsWalkable(n) && next.TryAdd(n, t)) queue.Enqueue(n);
        if (!next.ContainsKey(start)) return null;

        List<Tile> path = [start];
        while (path[^1] != goal) path.Add(next[path[^1]]);
        return path;
    }
}
