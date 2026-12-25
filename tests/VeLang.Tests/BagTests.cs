using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T2: túi đồ nhẹ, chọn hạt để gieo, lấy hàng khỏi kho.</summary>
public class BagTests
{
    private const string Seed = "hat_ngo", OtherSeed = "hat_dau";
    private static readonly GameData Data = GameData.Load(TestWorld.Files());
    private static readonly GameData TwoCrops = LoadTwoCrops();

    [Fact]
    public void Sowing_uses_one_seed()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(13, 13, Huong.Xuong);
        Assert.Equal(RuleIds.Gieo, sim.PressE());
        Assert.Equal([new SoHang(Seed, 98)], sim.State.NguoiChoi.Tui);
        Assert.Contains(new BagChanged(Seed, 98), sim.DrainEvents());
    }

    [Fact]
    public void Without_seeds_the_field_says_so()
    {
        Simulation sim = WithBag(Data, new SoHang(Seed, 1));
        sim.Execute(new SelectItem(Seed));
        sim.PutPlayer(13, 13, Huong.Xuong);
        sim.PressE();
        Assert.Empty(sim.State.NguoiChoi.Tui);
        Assert.Null(sim.State.NguoiChoi.DangChon);         // hết rồi thì thôi chọn
        sim.PutPlayer(14, 13, Huong.Xuong);
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.HET_HAT, sim.Execute(new Interact()));
    }

    [Fact]
    public void Selected_seed_is_sown_first()
    {
        Simulation sim = WithBag(TwoCrops, new SoHang(Seed, 5), new SoHang(OtherSeed, 1));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SelectItem("go")));
        Sow(13);
        Assert.Equal(Result.OK, sim.Execute(new SelectItem(OtherSeed)));
        Assert.Equal(OtherSeed, sim.State.NguoiChoi.DangChon);
        Sow(14);
        Sow(15);                                           // hạt đang chọn đã hết thì gieo hạt còn lại
        Assert.Equal(["ngo", "dau", "ngo"], sim.State.Ruong.Select(r => r.Cay));
        Assert.Equal([new SoHang(Seed, 3)], sim.State.NguoiChoi.Tui);

        void Sow(int x)
        {
            sim.PutPlayer(x, 13, Huong.Xuong);
            Assert.Equal(RuleIds.Gieo, sim.PressE());
        }
    }

    [Fact]
    public void Light_goods_go_into_the_bag_even_with_full_hands()
    {
        Simulation sim = WithBag(Data, new SoHang(Seed, 95));
        sim.State.NguoiChoi.Tay = new SoHang("go", 10);
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(5, 15), Seed, 6));
        sim.PutPlayer(5, 14, Huong.Xuong);
        Assert.Equal(RuleIds.Nhat, sim.PressE());
        Assert.Equal((99, 2, 10), (sim.State.NguoiChoi.Tui[0].So, sim.State.Dong[0].So, sim.State.NguoiChoi.Tay!.So));
        Assert.Equal(Result.TUI_DAY, sim.Execute(new Interact())); // phần dư nằm lại trên đất
        Assert.Equal(2, sim.State.Dong[0].So);
    }

    [Fact]
    public void Bag_has_a_limited_number_of_slots()
    {
        Dictionary<string, string> files = TwoCropFiles();
        files["data/can_bang.json"] = files["data/can_bang.json"].Replace("\"so_loai\": 12", "\"so_loai\": 1");
        Simulation sim = WithBag(GameData.Load(files), new SoHang(Seed, 5));
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(5, 15), OtherSeed, 6));
        sim.PutPlayer(5, 14, Huong.Xuong);
        Assert.Equal(Result.TUI_DAY, sim.Execute(new Interact()));
        Assert.Equal((1, 6), (sim.State.NguoiChoi.Tui.Count, sim.State.Dong[0].So));
    }

    [Fact]
    public void Goods_come_out_of_the_storage_by_the_armful()
    {
        Simulation sim = Simulation.NewGame(Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["ngo"]) = (12, 5);
        sim.PutPlayer(18, 11, Huong.Len);
        Assert.Equal(RuleIds.LayHang, sim.PeekInteract()?.ActionId);
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact())); // phím E không tự chọn món
        Assert.Null(sim.State.NguoiChoi.DangLam);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new TakeGoods("rom")));

        Assert.Equal(Result.OK, sim.Execute(new TakeGoods("go")));
        Assert.Equal((new SoHang("go", 10), 2), (sim.State.NguoiChoi.Tay, stock["go"]));
        Assert.Contains(new StorageChanged(2, "go", 2), sim.DrainEvents());
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new TakeGoods("go"))); // tay đang bận thì phải cất trước

        Assert.Equal(RuleIds.CatKho, sim.PressE());
        Assert.Equal((null, 12), (sim.State.NguoiChoi.Tay, stock["go"]));
        Assert.Equal(Result.OK, sim.Execute(new TakeGoods("ngo")));
        Assert.Equal((new SoHang("ngo", 5), 0), (sim.State.NguoiChoi.Tay, stock["ngo"]));
    }

    [Fact]
    public void Nothing_comes_out_away_from_the_door_or_from_an_empty_storage()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.PutPlayer(5, 15, Huong.Len);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new TakeGoods("ngo")));
        sim.State.CongTrinhList[1].TonKho!["ngo"] = 0;
        sim.PutPlayer(18, 11, Huong.Len);
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Interact()));
    }

    [Theory]
    [InlineData("{\"mon\":\"hat_ngo\",\"so\":99}", "{\"mon\":\"hat_ngo\",\"so\":0}")]
    [InlineData("{\"mon\":\"hat_ngo\",\"so\":99}", "{\"mon\":\"go\",\"so\":9}")]
    [InlineData("{\"mon\":\"hat_ngo\",\"so\":99}", "{\"mon\":\"hat_ngo\",\"so\":9},{\"mon\":\"hat_ngo\",\"so\":9}")]
    [InlineData("\"dang_chon\":null", "\"dang_chon\":\"go\"")]
    public void Save_with_a_wrong_bag_is_refused(string find, string replace)
    {
        string save = GameStateJson.ToJson(Simulation.NewGame(Data).State);
        Assert.Equal(2, save.Split(find).Length); // chỗ sửa phải có đúng một
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Data, GameStateJson.FromJson(save.Replace(find, replace))));
    }

    [Fact]
    public void Two_crops_cannot_share_a_seed()
    {
        Dictionary<string, string> files = TwoCropFiles();
        files["data/cay/dau.json"] = files["data/cay/dau.json"].Replace(OtherSeed, Seed);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(e.Errors, x => (x.File, x.Key) == ("data/cay/dau.json", "hat"));
    }

    private static Simulation WithBag(GameData data, params SoHang[] bag)
    {
        Simulation sim = Simulation.NewGame(data);
        sim.State.NguoiChoi.TuiList.Clear();
        sim.State.NguoiChoi.TuiList.AddRange(bag);
        return sim;
    }

    private static GameData LoadTwoCrops() => GameData.Load(TwoCropFiles());

    private static Dictionary<string, string> TwoCropFiles()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/mon.json"] = files["data/mon.json"].Replace("{\"id\": \"hat_ngo\"", $"{{\"id\": \"{OtherSeed}\", \"loai\": \"do_nhe\"}},\n  {{\"id\": \"hat_ngo\"");
        files["data/cay/dau.json"] = files["data/cay/ngo.json"].Replace("\"id\": \"ngo\"", "\"id\": \"dau\"").Replace("\"hat_ngo\"", $"\"{OtherSeed}\"");
        return files;
    }
}
