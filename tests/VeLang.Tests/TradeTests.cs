using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T5: thuyền buôn ghé bến ở bãi sông, kho thì ở làng cũ.</summary>
public class TradeTests
{
    private const string Boat = "data/thuyen.json";
    private static readonly Tile Pier = new(9, 9);
    private static readonly GameData Data = GameData.Load(AddBoat(TwoRegions.Files()));

    [Fact]
    public void Boat_comes_on_the_written_days_of_every_season()
    {
        Simulation sim = Simulation.NewGame(Data);
        List<int> days = [];
        List<int?> next = [];
        for (int day = 1; day <= 18; day++, sim.Execute(new Sleep()))
        {
            if (!sim.BoatIsHere) continue;
            days.Add(day);
            next.Add(sim.NextBoatDay);
        }
        Assert.Equal([2, 5, 16], days);
        Assert.Equal([5, 16, 19], next);
        Assert.Null(Simulation.NewGame(GameData.Load(TestWorld.Files())).NextBoatDay);
    }

    [Fact]
    public void Boat_that_comes_once_a_season_comes_back_a_season_later()
    {
        Simulation sim = Simulation.NewGame(GameData.Load(AddBoat(TwoRegions.Files(), "1")));
        Assert.True(sim.BoatIsHere);
        Assert.Equal(15, sim.NextBoatDay);
    }

    [Fact]
    public void Empty_pier_sells_nothing()
    {
        Simulation sim = AtThePier(day: 1);
        Assert.Equal(RuleIds.CauCa, sim.PeekInteract()?.ActionId);   // không có thuyền thì đứng đây câu cá
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", 1)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyAnimal("ga")));
    }

    [Fact]
    public void Trading_happens_only_at_the_pier()
    {
        Simulation sim = AtThePier();
        Assert.Equal(new Hint(RuleIds.MuaBan, Pier), sim.PeekInteract());
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));   // phải mở bảng, không có việc nào để đếm giờ
        Assert.Null(sim.State.NguoiChoi.DangLam);
        sim.PutPlayer(Pier.X - 2, Pier.Y, Huong.Trai);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", 1)));
        Assert.Equal(0, sim.State.Xu);
    }

    [Fact]
    public void Goods_are_sold_straight_from_the_storage_of_the_village()
    {
        Simulation sim = AtThePier();
        sim.State.CongTrinhList[1].TonKho!["ngo"] = 12;
        sim.DrainEvents();
        Assert.Equal(12, sim.InStock("ngo"));
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("ngo", 10)));
        Assert.Equal((30, 2), (sim.State.Xu, sim.InStock("ngo")));
        Assert.Contains(new MoneyChanged(30), sim.DrainEvents());

        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", 3)));     // chỉ còn 2
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", 0)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", -5)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("trung", 1)));   // thuyền này không mua trứng
        Assert.Equal((30, 2), (sim.State.Xu, sim.InStock("ngo")));
    }

    /// <summary>Bán tới hết phần dư thì vẫn còn mức để dành, mà nuôi gà, lấy tay thì vẫn dùng được phần đó.</summary>
    [Fact]
    public void Kept_goods_are_never_sold()
    {
        Dictionary<string, string> files = AddBoat(TwoRegions.Files());
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("\"giu_lai\": {}", "\"giu_lai\": {\"ngo\": 10}");
        Simulation sim = AtThePier(data: GameData.Load(files));
        TrangThaiCongTrinh storage = sim.State.CongTrinhList[1];
        storage.TonKho!["ngo"] = 12;
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new SellGoods("ngo", 3)));
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("ngo", 2)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellGoods("ngo", 1)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SetKeep("ngo", 0)));   // chỉ chỉnh ở cửa kho
        Assert.Equal(10, sim.KeepOf("ngo"));
    }

    [Fact]
    public void Keep_level_is_set_at_the_storage_door_and_does_not_stop_the_player()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data);
        sim.PutPlayer(18, 11, Huong.Len);
        Assert.Equal(Result.OK, sim.Execute(new SetKeep("ngo", 5)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SetKeep("ngo", -1)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SetKeep("ca_la", 5)));
        Assert.Equal((5, 0), (sim.KeepOf("ngo"), sim.KeepOf("go")));
        Simulation reloaded = new(data, GameStateJson.FromJson(GameStateJson.ToJson(sim.State)));
        Assert.Equal(5, reloaded.KeepOf("ngo"));
        Assert.Equal(Result.OK, sim.Execute(new TakeGoods("ngo")));
        Assert.Equal(new SoHang("ngo", 5), sim.State.NguoiChoi.Tay);
    }

    [Fact]
    public void Seeds_go_into_the_bag()
    {
        Simulation sim = AtThePier(money: 9);
        int before = sim.State.NguoiChoi.Tui[0].So;
        Assert.Equal(Result.TUI_DAY, sim.Execute(new BuyItem("hat_ngo", 1)));       // túi đang đầy 99 hạt
        sim.State.NguoiChoi.TuiList[0] = new SoHang("hat_ngo", before - 10);
        Assert.Equal(Result.OK, sim.Execute(new BuyItem("hat_ngo", 4)));
        Assert.Equal((1, before - 6), (sim.State.Xu, sim.State.NguoiChoi.Tui[0].So));
        Assert.Equal(Result.THIEU_XU, sim.Execute(new BuyItem("hat_ngo", 1)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyItem("hat_ngo", -4)));  // không mua âm để moi tiền
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyItem("rom", 1)));
        Assert.Equal((1, before - 6), (sim.State.Xu, sim.State.NguoiChoi.Tui[0].So));
    }

    [Fact]
    public void Materials_go_straight_into_the_storage()
    {
        Simulation sim = AtThePier(money: 100);
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        int room = Data.CongTrinh["kho_moc1"].Kho!.SucChua - stock.Values.Sum();
        Assert.Equal(Result.OK, sim.Execute(new BuyItem("go", 20)));
        Assert.Equal((40, 20), (sim.State.Xu, sim.InStock("go")));
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.DoesNotContain(sim.State.NguoiChoi.Tui, s => s.Mon == "go");
        Assert.Contains(new StorageChanged(2, "go", 20), sim.DrainEvents());
        Assert.Equal(Result.THIEU_XU, sim.Execute(new BuyItem("go", 20)));

        stock["ngo"] = stock.GetValueOrDefault("ngo") + room - 30;                  // chỉ còn 10 chỗ
        Assert.Equal(Result.HET_CHO_KHO, sim.Execute(new BuyItem("go", 11)));
        Assert.Equal((40, 20), (sim.State.Xu, sim.InStock("go")));
        Assert.Equal(Result.OK, sim.Execute(new BuyItem("go", 10)));
        StateCheck.Run(Data, sim.State);
    }

    [Fact]
    public void Materials_leave_room_for_what_villagers_are_bringing()
    {
        Simulation sim = AtThePier(money: 100);
        TrangThaiCongTrinh storage = sim.State.CongTrinhList[1];
        storage.TonKho!["ngo"] = Data.CongTrinh["kho_moc1"].Kho!.SucChua - 10;
        sim.State.DanLangList.Add(new TrangThaiDanLang("chu_kha", storage.Id, new Tile(18, 11), new Tile(18, 11), 0, false, new ViecCho(0, "rom", 4, storage.Id, TrangThaiViec.DangGanh), 1));
        Assert.Equal(Result.HET_CHO_KHO, sim.Check(new BuyItem("go", 7)));
        Assert.Equal(Result.OK, sim.Check(new BuyItem("go", 6)));
    }

    [Fact]
    public void Animals_go_home_until_the_coop_is_full()
    {
        Simulation sim = AtThePier(money: 34);
        for (int i = 0; i < 4; i++) Assert.Equal(Result.OK, sim.Execute(new BuyAnimal("ga")));
        Assert.Equal((6, 5), (sim.State.Xu, sim.State.VatNuoi.Count));
        Assert.Equal(Result.THIEU_XU, sim.Execute(new BuyAnimal("ga")));
        sim.State.Xu = 50;
        Assert.Equal(Result.OK, sim.Execute(new BuyAnimal("ga")));
        Assert.Equal(Result.HET_CHO_NUOI, sim.Execute(new BuyAnimal("ga")));        // chuồng nuôi tối đa 6
        Assert.Equal(43, sim.State.Xu);
        Assert.Equal(6, sim.State.VatNuoi.Select(a => a.Id).Distinct().Count());
        StateCheck.Run(Data, sim.State);

        sim.Execute(new Sleep());
        sim.PutPlayer(25, 10, Huong.Len);
        Assert.Equal(RuleIds.ChoAn, sim.PressE());                                  // 5 ngô chỉ đủ cho năm con
        Assert.Equal(5, sim.State.VatNuoi.Count(a => a.DaAn));
    }

    [Fact]
    public void Coop_under_construction_takes_no_animals()
    {
        Simulation sim = AtThePier(money: 34);
        sim.State.CongTrinhList[2].DemDaQua = 0;
        Assert.Equal(Result.HET_CHO_NUOI, sim.Execute(new BuyAnimal("ga")));
    }

    [Theory]
    [InlineData("\"xuan\": [2, 5]", "\"xuan\": [2, 15]", "ngay_ghe.xuan[1]")]
    [InlineData("\"xuan\": [2, 5]", "\"x\": [2]", "ngay_ghe.x")]
    [InlineData("\"ngo\": 3", "\"ngo\": 0", "thu_mua.ngo")]
    [InlineData("\"ngo\": 3", "\"hat_ngo\": 3", "thu_mua.hat_ngo")]     // hạt không vào kho nên không có gì để bán
    [InlineData("\"hat_ngo\": 2", "\"x\": 2", "ban.x")]
    [InlineData("\"ga\": 7", "\"ga\": -7", "ban_vat_nuoi.ga")]
    [InlineData("\"ga\": 7", "\"x\": 7", "ban_vat_nuoi.x")]
    [InlineData("\"lo_ban\": 5", "\"lo_ban\": 0", "lo_ban")]
    [InlineData("\"lo_ban_vat_lieu\": 20", "\"lo_ban_vat_lieu\": 0", "lo_ban_vat_lieu")]
    [InlineData("\"lo_thu_mua\": 10", "\"lo_thu_mua\": 0", "lo_thu_mua")]
    public void Bad_boat_is_reported(string find, string replace, string key)
    {
        Dictionary<string, string> files = AddBoat(TwoRegions.Files());
        Assert.Equal(2, files[Boat].Split(find).Length); // chỗ sửa phải có đúng một
        files[Boat] = files[Boat].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(e.Errors, x => (x.File, x.Key) == (Boat, key));
    }

    [Theory]
    [InlineData("\"ben_do\": [9, 9],", "", Boat, "ngay_ghe")]
    [InlineData("\"ben_do\": [9, 9]", "\"ben_do\": [9, 11]", TwoRegions.Riverside, "ben_do")]   // giữa sông
    public void Bad_pier_is_reported(string find, string replace, string file, string key)
    {
        Dictionary<string, string> files = AddBoat(TwoRegions.Files());
        files[TwoRegions.Riverside] = files[TwoRegions.Riverside].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Equal([(file, key)], e.Errors.Select(x => (x.File, x.Key)));
    }

    [Fact]
    public void Money_is_saved_and_never_negative()
    {
        Simulation sim = AtThePier(money: 34);
        string save = GameStateJson.ToJson(sim.State);
        Assert.Equal(34, GameStateJson.FromJson(save).Xu);
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, GameStateJson.FromJson(save.Replace("\"xu\":34", "\"xu\":-1"))));
    }

    /// <summary>Thêm bến ở bãi sông và thuyền ghé ngày 2, 5. Dùng chung với ván bấm bừa.</summary>
    internal static Dictionary<string, string> AddBoat(Dictionary<string, string> files, string days = "2, 5")
    {
        files[TwoRegions.Riverside] = files[TwoRegions.Riverside].Replace("\"diem_nghi\"", "\"ben_do\": [9, 9],\n  \"diem_nghi\"");
        files[Boat] =
            $$"""
            {
              "ngay_ghe": {"xuan": [{{days}}]},
              "thu_mua": {"ngo": 3, "go": 1},
              "ban": {"hat_ngo": 2, "go": 3},
              "ban_vat_nuoi": {"ga": 7},
              "lo_thu_mua": 10,
              "lo_ban": 5,
              "lo_ban_vat_lieu": 20
            }
            """;
        return files;
    }

    /// <summary>Đứng ở bến, quay mặt ra sông; ngày 2 là ngày thuyền ghé.</summary>
    internal static Simulation AtThePier(int day = 2, int money = 0, GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        while (sim.State.Ngay < day) sim.Execute(new Sleep());
        sim.State.Xu = money;
        sim.PutPlayer(TwoRegions.VillageExit.X, TwoRegions.VillageExit.Y - 1, Huong.Xuong);
        while (sim.Region.VungId != "bai_song") sim.Step(new MoveInput(0, 1));
        sim.PutPlayer(Pier.X, Pier.Y, Huong.Xuong);
        return sim;
    }
}
