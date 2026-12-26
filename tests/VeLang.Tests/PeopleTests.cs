using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>
/// Đầu việc M2-T7: ai về lúc nào, mỗi người đỡ việc gì, và trò chuyện. Bà Tơ ở sẵn trong nhà (32, 3), cửa (33, 6), ngồi
/// ở (29, 8). Kho cửa (18, 10), chuồng gà cửa (25, 10) có sẵn một con. Mỗi ô mất 24 bước.
/// </summary>
public class PeopleTests
{
    private const string BaTo = "ba_to", Kha = "chu_kha", May = "co_may", House = "nha_tranh", Coop = "chuong_ga";
    private const string Folder = "data/dan_lang/", Map = "data/ban_do/lang_cu_m1.json", Items = "data/mon.json";
    private static readonly GameData Data = GameData.Load(AddPeople(TestWorld.Files()));
    private static readonly Tile OldDoor = new(33, 6), Seat = new(29, 8), StorageDoor = new(18, 10), CoopDoor = new(25, 10);
    private static readonly Tile[] Corners = [new(1, 4), new(1, 14), new(1, 19)];

    [Fact]
    public void Resident_is_home_the_first_morning_and_walks_to_her_own_seat()
    {
        Simulation sim = Simulation.NewGame(Data);
        TrangThaiDanLang elder = Assert.Single(sim.State.DanLang);
        Assert.Equal((BaTo, OldDoor, false), (elder.Loai, elder.O, elder.MoiVe));
        StateCheck.Run(Data, sim.State);
        sim.Wait(4000);
        Assert.Equal((Seat, false), (elder.O, sim.IsHome(elder)));
        sim.Wait(Data.CanBang.BuocMoiNgay);
        Assert.Equal((OldDoor, true), (elder.O, sim.IsHome(elder)));
        sim.Execute(new Sleep());
        Assert.Single(sim.State.DanLang);
    }

    [Fact]
    public void Resident_is_not_a_new_household()
    {
        Simulation sim = Simulation.NewGame(GameData.Load(LevelTests.AddLevels(AddPeople(TestWorld.Files()))));
        Assert.Equal(1, sim.NextLevel!.Households);
        AddBuilding(sim, House, Corners[0]);
        sim.Execute(new Sleep());
        Assert.Equal(0, sim.NextLevel!.Households);
    }

    /// <summary>Người chờ chuồng gà thì có nhà trống cũng chưa về, và có chuồng mà hết nhà trống cũng chưa về.</summary>
    [Theory]
    [InlineData(1, 0, new[] { Kha })]
    [InlineData(2, 0, new[] { Kha })]
    [InlineData(2, 1, new[] { Kha, May })]
    [InlineData(1, 1, new[] { Kha })]
    [InlineData(0, 1, new string[0])]
    public void Newcomers_wait_for_their_building_and_an_empty_house(int houses, int coops, string[] expected)
    {
        Simulation sim = WithoutCoop();
        for (int i = 0; i < houses; i++) AddBuilding(sim, House, Corners[i]);
        for (int i = 0; i < coops; i++) AddBuilding(sim, Coop, new Tile(24, 18));
        for (int i = 0; i < 3; i++) sim.Execute(new Sleep());
        Assert.Equal([BaTo, .. expected], sim.State.DanLang.Select(v => v.Loai));
        StateCheck.Run(Data, sim.State);
    }

    /// <summary>Người trông gà đi nhặt trứng ở xa mấy cũng tới, nhưng chỉ trứng thôi.</summary>
    [Theory]
    [InlineData("trung", false)]
    [InlineData("go", true)]
    public void Eggs_are_never_too_far(string item, bool tooFar)
    {
        Simulation sim = WithPerson(May);
        sim.State.DanLangList.Add(new TrangThaiDanLang(Kha, sim.State.DanLang[^1].Nha, StorageDoor, StorageDoor, 0, moiVe: false, viec: null, ngayVe: 1));
        AddPile(sim, 5, 8, item, 3);
        Assert.Equal(tooFar, sim.IsTooFarToHaul(new Tile(5, 8)));
    }

    [Fact]
    public void Newcomer_waits_until_the_building_is_done()
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        const string coop = "data/cong_trinh/chuong_ga.json";
        files[coop] = files[coop].Replace("\"so_dem\": 1", "\"so_dem\": 3").Replace("[\"nen\", ", "[\"nen\", \"nen\", \"nen\", ");
        Simulation sim = WithoutCoop(GameData.Load(files));
        AddBuilding(sim, House, Corners[0]);
        AddBuilding(sim, House, Corners[1]);
        sim.Execute(new Sleep());                                                // Kha về, Mây chưa có chuồng
        AddBuilding(sim, Coop, new Tile(24, 18), nights: 0);
        sim.Execute(new Sleep());                                                // có thợ nên ba đêm còn hai
        Assert.Equal(2, sim.State.DanLang.Count);
        sim.Execute(new Sleep());
        Assert.Contains(new VillagerArrived(May, sim.State.CongTrinh.Last(c => c.Loai == House).Id), sim.DrainEvents());
    }

    /// <summary>Đích của đầu việc: có Cô Mây thì gà vẫn được ăn và trứng vẫn về kho, dù chuồng ở ngoài tầm kho.</summary>
    [Fact]
    public void Animals_need_no_player_once_the_carer_is_here()
    {
        Simulation sim = WithPerson(May);
        int far = AddBuilding(sim, Coop, new Tile(33, 20));                      // quá tầm 12 ô của kho
        for (int i = 0; i < 5; i++) sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "ga", far, daAn: false));
        sim.State.CongTrinh[1].TonKho!["ngo"] = 100;
        for (int day = 1; day <= 3; day++)
        {
            sim.Execute(new Sleep());
            Assert.Equal(6, sim.State.Dong.Where(d => d.Mon == "trung").Sum(d => d.So));     // trứng của hôm qua vừa đẻ sáng nay
            Assert.Equal((100 - 6 * day, 6 * (day - 1)), (sim.State.CongTrinh[1].Ton!["ngo"], sim.State.CongTrinh[1].Ton!.GetValueOrDefault("trung")));
        }
    }

    [Fact]
    public void Carer_feeds_every_coop_before_carrying_and_leaves_other_goods()
    {
        Simulation sim = WithPerson(May);
        int far = AddBuilding(sim, Coop, new Tile(33, 20));
        sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "ga", far, daAn: false));
        AddPile(sim, 25, 11, "trung", 3);
        AddPile(sim, 20, 12, "go", 5);
        sim.State.BuocTrongNgay = Data.CanBang.DanLang.BuocTimViec - 1;          // bước đầu tiên đã đúng lượt tìm việc
        TrangThaiDanLang may = sim.State.DanLang[^1];
        sim.DrainEvents();
        while (sim.State.VatNuoi.Any(a => !a.DaAn))
        {
            sim.Step(default);
            Assert.Null(may.Viec);
            Assert.True(sim.State.BuocTrongNgay < 5000, "Đi mãi chưa cho ăn xong.");
        }
        Assert.Equal(sim.State.VatNuoi.Select(a => new AnimalFed(a.Id)), sim.DrainEvents().OfType<AnimalFed>());   // chuồng gần trước
        sim.Wait(5000);
        Assert.Equal(3, sim.State.CongTrinh[1].Ton!["trung"]);
        Assert.Equal([("go", 5)], sim.State.Dong.Select(d => (d.Mon, d.So)));
        Assert.Contains(may.O, (Tile[])[CoopDoor, new(34, 22)]);                 // xong việc thì đứng trông chuồng
    }

    [Fact]
    public void Carer_waits_at_the_coop_when_the_food_runs_out()
    {
        Simulation sim = WithPerson(May);
        sim.State.CongTrinh[1].TonKho!["ngo"] = 0;
        sim.Wait(3000);
        Assert.Equal((CoopDoor, false), (sim.State.DanLang[^1].O, sim.State.VatNuoi[0].DaAn));
        sim.State.CongTrinh[1].TonKho!["ngo"] = 1;
        sim.Wait(30);
        Assert.True(sim.State.VatNuoi[0].DaAn);
    }

    /// <summary>Có thợ thì bớt một đêm, nhưng đêm nào cũng phải có nhà cao lên, nên không bao giờ xong ngay lúc đặt.</summary>
    [Theory]
    [InlineData(3, 2)]
    [InlineData(2, 1)]
    [InlineData(1, 1)]
    public void Builder_saves_one_night_but_never_the_last(int nights, int expected)
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        const string house = "data/cong_trinh/nha_tranh.json";
        files[house] = files[house].Replace("\"so_dem\": 2", $"\"so_dem\": {nights}")
            .Replace("[\"nen\", \"khung\", \"xong\"]", $"[{string.Join(", ", Enumerable.Repeat("\"nen\"", nights))}, \"xong\"]");
        GameData data = GameData.Load(files);
        foreach (bool helped in (bool[])[false, true])
        {
            Simulation sim = helped ? WithPerson(Kha, data) : Simulation.NewGame(data);
            Assert.Equal(helped ? expected : nights, sim.NightsToBuild(House));
            (sim.State.CongTrinh[1].TonKho!["go"], sim.State.CongTrinh[1].TonKho!["rom"]) = (60, 40);
            Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding(House, Corners[1])));
            TrangThaiCongTrinh placed = sim.State.CongTrinh[^1];
            int slept = 0;
            for (; placed.DemDaQua < nights; slept++) sim.Execute(new Sleep());
            Assert.Equal((helped ? expected : nights, nights), (slept, placed.DemDaQua));
        }
    }

    [Fact]
    public void Builder_stands_at_the_site_in_the_morning_and_carries_goods_otherwise()
    {
        Simulation sim = WithPerson(Kha);
        TrangThaiDanLang kha = sim.State.DanLang[^1];
        AddPile(sim, 20, 12, "go", 4);
        sim.Wait(1000);
        Assert.Equal(4, sim.State.CongTrinh[1].Ton!["go"]);                      // chưa có gì để dựng thì sáng cũng gánh

        AddBuilding(sim, House, Corners[1], nights: 0);
        AddPile(sim, 20, 12, "go", 4);
        sim.Wait(3000);
        Assert.Equal((new Tile(2, 17), null), (kha.O, kha.Viec));                // cửa căn nhà đang dựng
        Assert.Single(sim.State.Dong);
        WaitUntil(sim, 15);
        Assert.Empty(sim.State.Dong);
    }

    [Fact]
    public void Carrying_pole_doubles_what_the_player_carries()
    {
        foreach ((Simulation sim, int limit) in (IEnumerable<(Simulation, int)>)[(Simulation.NewGame(Data), 10), (WithPerson(Kha), 20)])
        {
            Assert.Equal(limit, sim.CarryLimit);
            AddPile(sim, 20, 20, "go", 50);
            sim.PutPlayer(20, 21, Huong.Len);
            sim.PressE();
            Assert.Equal(new SoHang("go", limit), sim.State.NguoiChoi.Tay);
            StateCheck.Run(Data, sim.State);
        }
    }

    [Fact]
    public void Talking_opens_a_conversation_and_changes_nothing()
    {
        Simulation sim = AtTheBanyan();
        Assert.Equal(new Hint(RuleIds.NoiChuyen, Seat, VillagerId: BaTo), sim.PeekInteract());
        string before = GameStateJson.ToJson(sim.State);
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));
        Conversation talk = sim.TalkHere()!;
        Assert.Equal((BaTo, null), (talk.VillagerId, talk.Relic));
        Assert.Equal(["chua_co_nha", "luon_noi"], talk.Lines);
        Assert.Equal(before, GameStateJson.ToJson(sim.State));

        sim.PutPlayer(28, 9, Huong.Xuong);
        Assert.Null(sim.TalkHere());
    }

    [Fact]
    public void Nobody_talks_through_the_door_and_the_silent_stay_silent()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.Wait(Data.CanBang.BuocMoiNgay);
        Assert.True(sim.IsHome(sim.State.DanLang[0]));
        sim.PutPlayer(OldDoor.X, OldDoor.Y + 1, Huong.Len);
        Assert.Null(sim.PeekInteract());

        sim = WithPerson(May);                                                   // Cô Mây ở đây không có câu nào
        VillagerSystem.PutAt(sim.State.DanLang[^1], new Tile(20, 20));
        sim.PutPlayer(20, 21, Huong.Len);
        Assert.Null(sim.PeekInteract());
    }

    /// <summary>Người gánh hàng hay đứng ngay cửa kho, không được chắn mất việc cất hàng của người chơi.</summary>
    [Fact]
    public void Work_comes_before_talk()
    {
        Simulation sim = AtTheBanyan();
        VillagerSystem.PutAt(sim.State.DanLang[0], StorageDoor);
        sim.State.NguoiChoi.Tay = new SoHang("go", 3);
        sim.PutPlayer(StorageDoor.X, StorageDoor.Y + 1, Huong.Len);
        Assert.Equal(RuleIds.CatKho, sim.PeekInteract()?.ActionId);
        sim.State.CongTrinh[1].TonKho!["ngo"] = 0;
        sim.State.NguoiChoi.Tay = null;
        Assert.Equal(RuleIds.NoiChuyen, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Relic_is_given_once_and_remembered()
    {
        Simulation sim = AtTheBanyan();
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveRelic("gach_hoa")));         // chưa có
        sim.State.NguoiChoi.TuiList.Add(new SoHang("gach_hoa", 1));
        Assert.Equal("gach_hoa", sim.TalkHere()!.Relic);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveRelic("hat_ngo")));          // bà không xin hạt
        sim.DrainEvents();
        Assert.Equal(Result.OK, sim.Execute(new GiveRelic("gach_hoa")));
        Assert.Equal([new BagChanged("gach_hoa", 0)], sim.DrainEvents());
        Assert.Equal(["gach_hoa"], sim.State.DoCuDaTrao);
        Assert.Null(sim.TalkHere()!.Relic);
        Assert.Contains("nho_gach", sim.TalkHere()!.Lines);

        GameState loaded = GameStateJson.FromJson(GameStateJson.ToJson(sim.State));
        Assert.Equal(["gach_hoa"], loaded.DoCuDaTrao);
        Assert.Equal(["gach_hoa"], sim.Snapshot().DoCuDaTrao);
        StateCheck.Run(Data, loaded);
        loaded.DoCuDaTraoList.Add("mon_la");
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, loaded));

        sim.PutPlayer(20, 20, Huong.Len);                                                 // không đứng trước ai
        sim.State.NguoiChoi.TuiList.Add(new SoHang("gach_hoa", 1));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveRelic("gach_hoa")));
    }

    /// <summary>Đáp lễ thì vào túi. Túi không nhét hết thì phần dư nằm dưới chân, không mất.</summary>
    [Theory]
    [InlineData(0, 12, 0)]
    [InlineData(90, 99, 3)]
    [InlineData(99, 99, 12)]
    public void Relic_is_answered_with_a_gift(int seedsBefore, int seedsAfter, int onTheGround)
    {
        Simulation sim = AtTheBanyan(GameData.Load(WithGift("{\"gach_hoa\": {\"hat_ngo\": 12}}")));
        sim.State.NguoiChoi.TuiList.Clear();
        if (seedsBefore > 0) sim.State.NguoiChoi.TuiList.Add(new SoHang("hat_ngo", seedsBefore));
        sim.State.NguoiChoi.TuiList.Add(new SoHang("gach_hoa", 1));
        Assert.Equal(Result.OK, sim.Execute(new GiveRelic("gach_hoa")));
        Assert.Equal([new SoHang("hat_ngo", seedsAfter)], sim.State.NguoiChoi.Tui);
        Assert.Equal(onTheGround == 0 ? [] : [(new Tile(Seat.X, Seat.Y + 1), "hat_ngo", onTheGround)], sim.State.Dong.Select(d => (d.O, d.Mon, d.So)));
    }

    [Theory]
    [InlineData("{\"gach_hoa\": {\"go\": 1}}", "dap_le.gach_hoa")]                  // đồ nặng không vào túi được
    [InlineData("{\"gach_hoa\": {\"hat_ngo\": 0}}", "dap_le.gach_hoa.hat_ngo")]
    [InlineData("{\"gach_hoa\": {\"x\": 1}}", "dap_le.gach_hoa.x")]
    [InlineData("{\"hat_ngo\": {\"hat_ngo\": 1}}", "dap_le.hat_ngo")]                 // món bà không nhận
    public void Bad_gift_is_reported(string gifts, string key) =>
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(WithGift(gifts))).Errors, e => e.Key == key);

    private static Dictionary<string, string> WithGift(string gifts)
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        files[Folder + "ba_to.json"] = files[Folder + "ba_to.json"].Replace("\"lich\"", $"\"dap_le\": {gifts}, \"lich\"");
        return files;
    }

    /// <summary>Mỗi điều kiện một dòng: ván mới ngày 1 trời nắng, rồi đổi đúng một thứ thì câu ấy hiện ra hoặc mất đi.</summary>
    [Theory]
    [InlineData("\"tu_ngay\": 2", false, "ngay")]
    [InlineData("\"den_ngay\": 1", true, "ngay")]
    [InlineData("\"mua\": true", false, "ngay")]                                 // ngày 2 mưa và có thuyền
    [InlineData("\"thuyen\": true", false, "ngay")]
    [InlineData("\"dang_dung\": true", false, "dang_dung")]
    [InlineData("\"co_cong_trinh\": \"nha_tranh\"", false, "nha")]
    [InlineData("\"chua_co_cong_trinh\": \"nha_tranh\"", true, "nha")]
    [InlineData("\"chua_co_cong_trinh\": \"nha_tranh\"", true, "dang_dung")]     // đang dựng cũng là có rồi
    [InlineData("\"co_nguoi\": \"chu_kha\"", false, "nguoi")]
    [InlineData("\"chua_co_nguoi\": \"chu_kha\"", true, "nguoi")]
    [InlineData("\"da_trao\": \"gach_hoa\"", false, "trao")]
    [InlineData("\"den_ngay\": 1, \"chua_co_cong_trinh\": \"nha_tranh\"", true, "ngay")]
    [InlineData("\"den_ngay\": 1, \"chua_co_cong_trinh\": \"nha_tranh\"", true, "nha")]
    public void Line_shows_only_while_its_condition_holds(string condition, bool atFirst, string change)
    {
        Dictionary<string, string> files = AddPeople(TwoRegions.Files());
        files[Folder + "ba_to.json"] = files[Folder + "ba_to.json"].Replace("\"loi\": [", $"\"loi\": [{{\"id\": \"thu\", \"khi\": {{{condition}}}}}, ");
        files["data/thoi_tiet.json"] = files["data/thoi_tiet.json"].Replace("{}", "{\"xuan\": [2]}");
        TradeTests.AddBoat(files, "2");
        Simulation sim = AtTheBanyan(GameData.Load(files));
        Assert.Equal(atFirst, sim.TalkHere()!.Lines.Contains("thu"));
        switch (change)
        {
            case "ngay": sim.State.Ngay = 2; break;
            case "dang_dung": AddBuilding(sim, House, Corners[0], nights: 0); break;
            case "nha": AddBuilding(sim, House, Corners[0]); break;
            case "nguoi": sim.State.DanLangList.Add(new TrangThaiDanLang(Kha, 1, StorageDoor, StorageDoor, 0, moiVe: false, viec: null, ngayVe: 1)); break;
            case "trao": sim.State.DoCuDaTraoList.Add("gach_hoa"); break;
        }
        Assert.Equal(!atFirst, sim.TalkHere()!.Lines.Contains("thu"));
    }

    [Fact]
    public void Unfinished_house_is_neither_missing_nor_done()
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        files[Folder + "ba_to.json"] = files[Folder + "ba_to.json"].Replace("\"loi\": [", "\"loi\": [{\"id\": \"thu\", \"khi\": {\"co_cong_trinh\": \"nha_tranh\"}}, ");
        Simulation sim = AtTheBanyan(GameData.Load(files));
        AddBuilding(sim, House, Corners[0], nights: 1);
        Assert.Equal(["luon_noi"], sim.TalkHere()!.Lines);
    }

    [Theory]
    [InlineData("chu_kha.json", "\"ve_khi\": {\"cong_trinh\": \"nha_tranh\"},", "", "ve_khi")]                 // không có nhà sẵn mà cũng không chờ gì
    [InlineData("ba_to.json", "\"id\": \"ba_to\",", "\"id\": \"ba_to\", \"ve_khi\": {\"cong_trinh\": \"nha_tranh\"},", "ve_khi")]
    [InlineData("chu_kha.json", "\"bot_dem\": 1", "\"bot_dem\": -1", "bot_dem")]
    [InlineData("chu_kha.json", "\"dung_nha\"", "\"lam_viec\"", "bot_dem")]
    [InlineData("chu_kha.json", "\"them_suc_ganh\": 10", "\"them_suc_ganh\": -1", "them_suc_ganh")]
    [InlineData("co_may.json", "\"cham_vat_nuoi\"", "\"ngu\"", "lich[0].lam")]
    [InlineData("ba_to.json", "[\"gach_hoa\"]", "[\"x\"]", "nhan_do_cu[0]")]
    [InlineData("ba_to.json", "[\"gach_hoa\"]", "[\"go\"]", "nhan_do_cu[0]")]
    [InlineData("ba_to.json", "[\"gach_hoa\"]", "[\"gach_hoa\", \"gach_hoa\"]", "nhan_do_cu[1]")]
    [InlineData("ba_to.json", "{\"id\": \"luon_noi\"}", "{\"id\": \"luon_noi\", \"khi\": {\"mua\": true}}", "loi")]
    [InlineData("ba_to.json", "{\"id\": \"luon_noi\"}", "{\"id\": \"luon_noi\"}, {\"id\": \"luon_noi\"}", "loi")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{}", "loi[1].khi")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"da_trao\": \"hat_ngo\"}", "loi[1].khi.da_trao")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"tu_ngay\": 0}", "loi[1].khi")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"tu_ngay\": 3, \"den_ngay\": 2}", "loi[1].khi")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"co_cong_trinh\": \"x\"}", "loi[1].khi.co_cong_trinh")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"chua_co_cong_trinh\": \"x\"}", "loi[1].khi.chua_co_cong_trinh")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"co_nguoi\": \"x\"}", "loi[1].khi.co_nguoi")]
    [InlineData("ba_to.json", "{\"da_trao\": \"gach_hoa\"}", "{\"chua_co_nguoi\": \"x\"}", "loi[1].khi.chua_co_nguoi")]
    [InlineData("../ban_do/lang_cu_m1.json", "\"dan_lang\": [\"ba_to\"]", "\"dan_lang\": [\"ba_to\", \"ba_to\"]", "cong_trinh[3].dan_lang")]
    [InlineData("../ban_do/lang_cu_m1.json", "\"dan_lang\": [\"ba_to\"]", "\"dan_lang\": [\"x\"]", "cong_trinh[3].dan_lang[0]")]
    [InlineData("../ban_do/lang_cu_m1.json", "\"ba_to\": [29, 8]", "\"ba_to\": [30, 8]", "cho_nghi.ba_to")]    // giữa thân cây đa
    [InlineData("../ban_do/lang_cu_m1.json", "\"ba_to\": [29, 8]", "\"x\": [29, 8]", "cho_nghi.x")]
    public void Bad_person_is_reported(string file, string find, string replace, string key)
    {
        string path = file.StartsWith("../") ? file.Replace("../", "data/") : Folder + file;
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        Assert.Contains(find, files[path]);
        files[path] = files[path].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File.EndsWith(file.Split('/')[^1]) && e.Key == key);
    }

    [Theory]
    [InlineData("noi.ba_to.luon_noi")]
    [InlineData("chuyen.gach_hoa")]
    public void Every_line_and_story_needs_words(string key)
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        DataException e = Assert.Throws<DataException>(() => DisplayData.Load(files, Data));
        Assert.Contains(e.Errors, error => error.Key == key);
    }

    /// <summary>Chỗ ngồi của ai cũng phải luôn tới được, nên không dựng nhà lên đó.</summary>
    [Fact]
    public void Nothing_is_built_on_a_seat()
    {
        Dictionary<string, string> files = AddPeople(TestWorld.Files());
        files[Map] = files[Map].Replace("[29, 8]", "[27, 19]");
        foreach ((GameData data, Result expected) in (IEnumerable<(GameData, Result)>)[(Data, Result.OK), (GameData.Load(files), Result.CHAN_DUONG)])
        {
            Simulation sim = Simulation.NewGame(data);
            (sim.State.CongTrinh[1].TonKho!["go"], sim.State.CongTrinh[1].TonKho!["rom"]) = (60, 40);
            Assert.Equal(expected, sim.Check(new PlaceBuilding(House, new Tile(26, 18))));
        }
    }

    /// <summary>Bà Tơ ở sẵn; Chú Kha dựng nhà và cho quang gánh; Cô Mây chờ chuồng gà.</summary>
    internal static Dictionary<string, string> AddPeople(Dictionary<string, string> files)
    {
        const string balance = "data/can_bang.json", coop = "data/cong_trinh/chuong_ga.json", old = "data/cong_trinh/nha_ba_to.json";
        files[old] = files["data/cong_trinh/nha_nguoi_choi.json"].Replace("nha_nguoi_choi", "nha_ba_to").Replace("\"cho_ngu\": true", "\"nguoi\": 1");
        files[Map] = files[Map].Replace("\"vat_nuoi\": [\"ga\"]}", "\"vat_nuoi\": [\"ga\"]},\n    {\"loai\": \"nha_ba_to\", \"o\": [32, 3], \"dan_lang\": [\"ba_to\"]}")
            .Replace("\"diem_nghi\"", "\"cho_nghi\": {\"ba_to\": [29, 8]},\n  \"diem_nghi\"");
        files[balance] = files[balance].Replace("\"nha_tranh\"", "\"nha_tranh\", \"chuong_ga\"");
        Assert.Contains("\"so_dem\": 1", files[coop]);
        if (!files[Items].Contains("gach_hoa")) files[Items] = files[Items].Replace("\n]", ",\n  {\"id\": \"gach_hoa\", \"loai\": \"do_nhe\"}\n]");
        files[Folder + "ba_to.json"] =
            """
            {"id": "ba_to", "nhan_do_cu": ["gach_hoa"], "lich": [{"tu": "06:00", "lam": "nghi"}, {"tu": "20:00", "lam": "o_nha"}],
             "loi": [{"id": "chua_co_nha", "khi": {"chua_co_cong_trinh": "nha_tranh"}}, {"id": "nho_gach", "khi": {"da_trao": "gach_hoa"}}, {"id": "luon_noi"}]}
            """;
        files[Folder + "co_may.json"] =
            """
            {"id": "co_may", "ve_khi": {"cong_trinh": "chuong_ga"},
             "lich": [{"tu": "06:00", "lam": "cham_vat_nuoi"}, {"tu": "11:00", "lam": "nghi"}, {"tu": "13:00", "lam": "cham_vat_nuoi"}, {"tu": "17:00", "lam": "nghi"}, {"tu": "20:00", "lam": "o_nha"}]}
            """;
        files[Folder + "chu_kha.json"] = files[Folder + "chu_kha.json"].Replace("\"lich\"", "\"bot_dem\": 1,\n  \"them_suc_ganh\": 10,\n  \"lich\"")
            .Replace("{\"tu\": \"06:00\", \"lam\": \"lam_viec\"}", "{\"tu\": \"06:00\", \"lam\": \"dung_nha\"}");
        return files;
    }

    /// <summary>Bà Tơ đã ra chỗ ngồi, người chơi đứng ngay dưới nhìn lên.</summary>
    private static Simulation AtTheBanyan(GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        VillagerSystem.PutAt(sim.State.DanLang[0], Seat);
        sim.PutPlayer(Seat.X, Seat.Y + 1, Huong.Len);
        return sim;
    }

    /// <summary>06:00, người này đã ở căn nhà (1, 4) và đang đứng ở cửa kho.</summary>
    private static Simulation WithPerson(string person, GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        int house = AddBuilding(sim, House, Corners[0]);
        sim.State.DanLangList.Add(new TrangThaiDanLang(person, house, StorageDoor, StorageDoor, 0, moiVe: false, viec: null, ngayVe: 1));
        return sim;
    }

    private static Simulation WithoutCoop(GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        sim.State.CongTrinhList.RemoveAt(2);
        sim.State.VatNuoiList.Clear();
        sim.Map.Refresh();
        return sim;
    }

    /// <returns>Id của công trình vừa thêm. Không nói mấy đêm thì là đã xong.</returns>
    private static int AddBuilding(Simulation sim, string id, Tile at, int? nights = null)
    {
        int next = sim.State.IdKe++;
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(next, id, at, nights ?? Data.CongTrinh[id].SoDem));
        sim.Map.Refresh();
        return next;
    }

    private static void AddPile(Simulation sim, int x, int y, string item, int amount) =>
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(x, y), item, amount));

    private static void WaitUntil(Simulation sim, int hour) =>
        sim.Wait((hour * 60 - Data.CanBang.GioDay.Minutes) * Data.CanBang.BuocMoiPhutGame - sim.State.BuocTrongNgay);
}
