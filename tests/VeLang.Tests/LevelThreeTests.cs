using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Mốc 4 đợt ba: xưởng, chuồng heo, chuồng trâu, ao, mương, đường gạch và kho lên bậc, trên dữ liệu thật.</summary>
public class LevelThreeTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());

    /// <summary>Bãi trống phía nam làng, hàng 25 tới 35.</summary>
    private static readonly Tile Spot = new(2, 25), SecondSpot = new(8, 25);

    [Fact]
    public void Workshop_runs_once_a_day_and_the_goods_wait_at_the_door_next_morning()
    {
        Simulation sim = Stocked(("dat_set", 30));
        TrangThaiCongTrinh kiln = Put(sim, "lo_gach", Spot);
        StandAtDoor(sim, kiln);
        Assert.Equal((RuleIds.LamXuong, "gach"), (sim.PeekInteract()!.Value.ActionId, sim.PeekInteract()!.Value.ItemId));
        sim.PressE();
        Assert.Equal((20, 20), (sim.InStock("dat_set"), kiln.Me!["gach"]));
        Assert.Null(sim.PeekInteract());
        Assert.Equal(RuleIds.DangLamXuong, sim.LookingAt());
        Assert.Equal(0, sim.State.Total("gach"));

        sim.Execute(new Sleep());
        Assert.Null(kiln.Me);
        Assert.Equal(new SoHang("gach", 20), sim.State.Dong.Where(d => d.O == Door(kiln)).Select(d => new SoHang(d.Mon, d.So)).Single());
    }

    [Fact]
    public void Kiln_makes_what_the_village_has_less_of()
    {
        Simulation sim = Stocked(("dat_set", 5), ("gach", 12), ("ngoi", 3));
        TrangThaiCongTrinh kiln = Put(sim, "lo_gach", Spot);
        StandAtDoor(sim, kiln);
        sim.PressE();
        Assert.Equal((1, "ngoi", 4), (sim.InStock("dat_set"), kiln.Me!.Single().Key, kiln.Me!.Single().Value));   // năm đất chỉ đủ hai mẻ
    }

    /// <summary>Ông Gốm nung tới khi kho đủ gạch ngói thì nghỉ, người chơi thì vẫn nung thêm được.</summary>
    [Fact]
    public void Keeper_rests_when_the_village_has_enough()
    {
        int enough = Data.CongTrinh["lo_gach"].CheBien!.DuLaNghi!.Value;
        Simulation sim = Stocked(("dat_set", 30), ("gach", enough), ("ngoi", enough));
        TrangThaiCongTrinh kiln = Put(sim, "lo_gach", Spot);
        Move(sim, "ong_gom", Put(sim, "nha_tranh", SecondSpot));
        sim.Wait(StepAt(17));
        Assert.Null(kiln.Me);
        StandAtDoor(sim, kiln);
        Assert.Equal(RuleIds.LamXuong, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Without_goods_the_workshop_says_so()
    {
        Simulation sim = Stocked(("dat_set", 1));
        StandAtDoor(sim, Put(sim, "lo_gach", Spot));
        Assert.Equal(Result.THIEU_NGUYEN_LIEU, sim.Execute(new Interact()));
    }

    /// <summary>Chú Kha tự ra xưởng, nhưng luôn chừa lại một trăm gỗ để người chơi dựng nhà.</summary>
    [Theory]
    [InlineData(150, 138)]
    [InlineData(103, 103)]
    public void Keeper_runs_the_workshop_but_leaves_wood_for_building(int wood, int left)
    {
        Simulation sim = Stocked(("go", wood));
        TrangThaiCongTrinh shop = Put(sim, "xuong_moc", Spot);
        Move(sim, "chu_kha", Put(sim, "nha_tranh", SecondSpot));
        sim.Execute(new Sleep());
        sim.State.DongList.Clear();
        Fill(sim, ("go", wood));
        sim.Wait(StepAt(17));
        Assert.Equal(left, sim.InStock("go"));
        Assert.Equal(left < wood, shop.Me != null);
    }

    [Fact]
    public void Batch_survives_saving()
    {
        Simulation sim = Stocked(("thoc", 9));
        TrangThaiCongTrinh mill = Put(sim, "coi_xay", Spot);
        StandAtDoor(sim, mill);
        sim.PressE();
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        StateCheck.Run(Data, loaded.State);
        foreach (Simulation s in (Simulation[])[sim, loaded]) s.Execute(new Sleep());
        Assert.Equal((8, 4), (loaded.State.Total("gao"), loaded.State.Total("cam")));
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(loaded.Snapshot()));
    }

    /// <summary>Heo ăn thứ kho đang dư nhất, cho phân bón, và không có cách nào mất con nào.</summary>
    [Fact]
    public void Pigs_eat_what_is_plentiful_and_give_manure()
    {
        Simulation sim = Stocked(("cam", 1), ("ca_chua", 20));
        TrangThaiCongTrinh sty = Put(sim, "chuong_heo", Spot);
        foreach (int i in (int[])[0, 1]) sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "heo", sty.Id, daAn: false));
        StandAtDoor(sim, sty);
        Assert.Equal(RuleIds.ChoAn, sim.PressE());
        Assert.Equal((1, 16), (sim.InStock("cam"), sim.InStock("ca_chua")));
        sim.Execute(new Sleep());
        Assert.Equal(2, sim.State.Total("phan_bon"));
        for (int i = 0; i < 10; i++) sim.Execute(new Sleep());   // bỏ đói mười ngày cũng không sao
        Assert.Equal(2, sim.State.VatNuoi.Count(a => a.Loai == "heo"));
        Assert.DoesNotContain("heo", Data.Thuyen.ThuMua.Keys);
    }

    [Fact]
    public void Manure_ripens_a_crop_one_night_sooner_but_only_once_a_day()
    {
        Simulation sim = Stocked();
        Give(sim, "phan_bon", 3);
        TrangThaiRuong crop = Plant(sim, new Tile(7, 14));
        crop.DaTuoi = true;
        sim.PutPlayer(7, 15, Huong.Len);
        Assert.Equal(RuleIds.BonPhan, sim.PressE());
        Assert.Equal((1, true), (crop.Lon, crop.DaBon));
        Assert.NotEqual(RuleIds.BonPhan, sim.PeekInteract()?.ActionId);
        sim.Execute(new Sleep());
        Assert.Equal((2, false), (crop.Lon, crop.DaBon));
    }

    [Theory]
    [InlineData(true, 3)]
    [InlineData(false, 1)]
    public void Fed_buffalo_sows_a_whole_row(bool fed, int sown)
    {
        Simulation sim = Stocked();
        Give(sim, "hat_ngo", 10);
        TrangThaiCongTrinh barn = Put(sim, "chuong_trau", Spot);
        sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "trau", barn.Id, daAn: fed));
        sim.PutPlayer(8, 13, Huong.Xuong);
        int seeds = sim.State.Total("hat_ngo");
        Assert.Equal(RuleIds.Gieo, sim.PressE());
        Assert.Equal((sown, seeds - sown), (sim.State.Ruong.Count, sim.State.Total("hat_ngo")));
    }

    [Fact]
    public void Pond_gives_something_of_the_season_every_morning_and_keeps_ducks()
    {
        Simulation sim = Stocked(("cam", 5));
        TrangThaiCongTrinh pond = Put(sim, "ao_ca", Spot);
        TrangThaiVatNuoi duck = new(sim.State.IdKe++, "vit", pond.Id, daAn: true);
        sim.State.VatNuoiList.Add(duck);
        Assert.Contains(sim.PlaceOf(duck)!.Value, Data.CongTrinh["ao_ca"].FootprintAt(pond.O));
        sim.Execute(new Sleep());
        Assert.Equal((1, 1), (sim.State.Total("ca_diec"), sim.State.Total("trung_vit")));
    }

    [Fact]
    public void Ditch_waters_the_fields_beside_it_only_when_joined_to_water()
    {
        Simulation sim = Stocked();
        TrangThaiRuong near = Plant(sim, new Tile(11, 14)), far = Plant(sim, new Tile(6, 17));
        foreach (int y in (int[])[14, 15]) Put(sim, "muong_nuoc", new Tile(13, y));   // chưa nối vào đâu
        Assert.False(sim.Map.IsIrrigated(near.O));
        Put(sim, "gieng", new Tile(14, 14));
        Assert.True(sim.Map.IsIrrigated(near.O));
        Assert.False(sim.Map.IsIrrigated(far.O));
        sim.PutPlayer(11, 13, Huong.Xuong);
        Assert.Null(sim.PeekInteract());   // khỏi tưới
        sim.Execute(new Sleep());
        Assert.Equal((1, 0), (near.Lon, far.Lon));
    }

    [Fact]
    public void Brick_road_is_faster_for_everybody()
    {
        Simulation sim = Stocked();
        double before = Walk(sim);
        for (int x = 2; x < 20; x++) Put(sim, "duong_gach", new Tile(x, 29));
        Assert.Equal(before * Data.CongTrinh["duong_gach"].DiNhanh, Walk(sim), 1);
        Assert.True(Data.CanBang.StepsPerTile(1.4) < Data.CanBang.StepsPerTile());

        static double Walk(Simulation sim)
        {
            sim.PutPlayer(4, 29, Huong.Phai);
            for (int i = 0; i < 60; i++) sim.Step(new MoveInput(1, 0));
            return sim.State.NguoiChoi.X - 4.5;
        }
    }

    [Fact]
    public void Storage_grows_with_the_workshop_then_with_the_buffalo_and_the_road()
    {
        Simulation sim = Stocked();
        Kho shed = Data.CongTrinh["kho_nho"].Kho!;
        Assert.Equal((0, shed), (sim.StoreLevel, sim.Upgraded(shed)));
        Put(sim, "xuong_moc", Spot);
        Assert.Equal((1, (int)(shed.SucChua * 2.5), 18.0), (sim.StoreLevel, sim.Upgraded(shed).SucChua, sim.Upgraded(shed).Tam));
        TrangThaiCongTrinh barn = Put(sim, "chuong_trau", SecondSpot);
        sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "trau", barn.Id, daAn: false));
        for (int x = 2; x < 13; x++) Put(sim, "duong_gach", new Tile(x, 29));
        Assert.Equal(1, sim.StoreLevel);
        Put(sim, "duong_gach", new Tile(13, 29));
        Assert.Equal((2, shed.SucChua * 6), (sim.StoreLevel, sim.Upgraded(shed).SucChua));
    }

    /// <summary>Làng cấp 3 có đủ đất: mọi công trình cấp 2 và 3 cùng nhà cho bốn hộ đều đặt được trên bản đồ thật, gần kho trước.</summary>
    [Fact]
    public void There_is_room_for_everything_of_level_three()
    {
        Simulation sim = Stocked();
        string[] plan = ["nha_tranh", "chuong_ga", "san_phoi", "gieng", "nha_tranh", "kho_thoc", "nha_tranh", "kho_chung", "quan_nuoc", "nha_tranh", "chuong_heo", "ao_ca", "xuong_moc", "lo_gach", "coi_xay", "chuong_trau"];
        foreach (string id in plan)
        {
            Tile[] free = [.. new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).OrderBy(t => Math.Abs(t.X - 16) + Math.Abs(t.Y - 15)).Where(t => sim.Check(new PlaceBuilding(id, t)) is Result.OK or Result.CHUA_DU_CAP or Result.THIEU_VAT_LIEU && FitsFree(sim, id, t))];
            Assert.True(free.Length > 0, $"Hết chỗ cho {id}, đã đặt {sim.State.CongTrinh.Count}.");
            Put(sim, id, free[0]);
        }
    }

    [Theory]
    [InlineData("data/cong_trinh/lo_gach.json", "\"so_me\": 5", "\"so_me\": 0", "che_bien.so_me")]
    [InlineData("data/cong_trinh/lo_gach.json", "\"gach\": 4", "\"lua_tuoi\": 4", "che_bien.cong_thuc[0]")]
    [InlineData("data/cong_trinh/muong_nuoc.json", "\"dan_nuoc\": 2", "\"dan_nuoc\": 0", "dan_nuoc")]
    [InlineData("data/cong_trinh/duong_gach.json", "1.4", "0.5", "di_nhanh")]
    [InlineData("data/dan_lang/ong_gom.json", "\"trong_xuong\": \"lo_gach\"", "\"trong_xuong\": \"coi_xay\"", "trong_xuong")]
    [InlineData("data/can_bang.json", "\"suc_ganh\": 40", "\"suc_ganh\": 5", "nang_kho[1]")]
    [InlineData("data/can_bang.json", "\"phan_bon\": \"phan_bon\"", "\"phan_bon\": \"go\"", "phan_bon")]
    public void Bad_data_is_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    /// <summary>Thêm một cái xưởng và phân bón vào làng thử, để ván bấm bừa đụng tới cả hai.</summary>
    internal static void AddWorkshop(Dictionary<string, string> files)
    {
        const string map = "data/ban_do/lang_cu_m1.json", balance = "data/can_bang.json", items = "data/mon.json", keeper = "data/dan_lang/chu_kha.json";
        files["data/cong_trinh/xuong.json"] =
            """
            {"id": "xuong", "nhom": "san_xuat", "kich_thuoc": [2, 2], "cua": 0, "chi_phi": {}, "so_dem": 0, "cap_lang": 1,
             "che_bien": {"so_me": 2, "cong_thuc": [{"vao": {"ngo": 2}, "ra": {"rom": 3, "trung": 1}}, {"vao": {"rom": 1}, "ra": {"go": 1}}]}, "hinh": ["xong"]}
            """;
        files[map] = files[map].Replace("\"cong_trinh\": [", "\"cong_trinh\": [{\"loai\": \"xuong\", \"o\": [6, 12]},");
        files[balance] = files[balance].Replace("\"dung_duoc\"", "\"phan_bon\": \"phan_bon\",\n  \"dung_duoc\"");
        files[items] = files[items].Replace("\n]", ",\n  {\"id\": \"phan_bon\", \"loai\": \"do_nhe\"}\n]");
        files["data/vat_nuoi/ga.json"] = files["data/vat_nuoi/ga.json"].Replace("\"trung\": 1", "\"trung\": 1, \"phan_bon\": 1");
        files[keeper] = files[keeper].Replace("\"lich\"", "\"trong_xuong\": \"xuong\", \"lich\"");
    }

    internal static int StepAt(int hour) => (hour - 6) * 60 * Data.CanBang.BuocMoiPhutGame;

    /// <summary>Ván mới, kho nhỏ chỉ có đúng những món này.</summary>
    internal static Simulation Stocked(params (string Item, int Amount)[] goods)
    {
        Simulation sim = Simulation.NewGame(Data);
        Fill(sim, goods);
        return sim;
    }

    internal static void Fill(Simulation sim, params (string Item, int Amount)[] goods)
    {
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        stock.Clear();
        foreach ((string item, int amount) in goods) stock[item] = amount;
    }

    /// <summary>Một công trình đã xong, đặt thẳng xuống, không qua lệnh.</summary>
    internal static TrangThaiCongTrinh Put(Simulation sim, string id, Tile origin)
    {
        CongTrinh def = Data.CongTrinh[id];
        TrangThaiCongTrinh building = new(sim.State.IdKe++, id, origin, def.SoDem, def.Kho == null ? null : new Dictionary<string, int>());
        sim.Region.CongTrinhList.Add(building);
        foreach (Tile t in def.FootprintAt(origin))
            if (sim.Map.ResourceAt(t) != null) sim.Region.DaLayList.Add(new TaiNguyenDaLay(t, 1));
        sim.Map.Refresh();
        return building;
    }

    internal static bool FitsFree(Simulation sim, string id, Tile origin)
    {
        CongTrinh def = Data.CongTrinh[id];
        return def.FootprintAt(origin).Append(def.AccessAt(origin)).All(t => sim.Map.Contains(t) && sim.Map.BuildingOn(t) == null && sim.Map.RuinOn(t) == null && sim.Map.GroundAt(t).Di && !sim.Map.GroundAt(t).Gieo
            && !sim.Region.CongTrinh.Any(c => Data.CongTrinh[c.Loai].AccessAt(c.O) == t)) && def.FootprintAt(origin).All(t => def.FitsOn(sim.Map.GroundAt(t)));
    }

    internal static void Move(Simulation sim, string villager, TrangThaiCongTrinh house) =>
        sim.Region.DanLangList.Add(new TrangThaiDanLang(villager, house.Id, Door(house), Door(house), 0, moiVe: false, viec: null, ngayVe: 1));

    private static TrangThaiRuong Plant(Simulation sim, Tile t)
    {
        TrangThaiRuong crop = new(t, "ngo", lon: 0, daTuoi: false);
        sim.State.RuongList.Add(crop);
        return crop;
    }

    private static void Give(Simulation sim, string item, int amount) => sim.State.NguoiChoi.TuiList.Add(new SoHang(item, amount));

    internal static Tile Door(TrangThaiCongTrinh c) => Data.CongTrinh[c.Loai].DoorAt(c.O);

    internal static void StandAtDoor(Simulation sim, TrangThaiCongTrinh c) => sim.PutPlayer(Door(c).X, Door(c).Y, Huong.Len);
}
