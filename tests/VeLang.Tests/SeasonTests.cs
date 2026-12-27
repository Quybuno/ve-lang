using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M3-T10: đổi mùa, cây cắt xong mọc lại, thuyền bán hạt đúng lúc. Mùa trong bộ dữ liệu thử dài bốn ngày.</summary>
public class SeasonTests
{
    private const string Weather = "data/thoi_tiet.json", Greens = "data/cay/rau.json", Boat = "data/thuyen.json", Text = "data/chu/vi.json";
    private const int DaysInSeason = 4;
    private static readonly Tile Plot = new(13, 14);

    [Fact]
    public void Seasons_follow_the_written_list_and_come_around_again()
    {
        Simulation sim = Simulation.NewGame(Load());
        List<string> seasons = [];
        for (int day = 1; day <= 9; day++)
        {
            seasons.Add(sim.Season);
            sim.DrainEvents();
            sim.Execute(new Sleep());
            string[] started = [.. sim.DrainEvents().OfType<SeasonStarted>().Select(e => e.Season)];
            Assert.Equal(day % DaysInSeason == 0 ? [sim.Season] : [], started);
        }
        Assert.Equal(["xuan", "xuan", "xuan", "xuan", "ha", "ha", "ha", "ha", "xuan"], seasons);
        Assert.Equal((10, 2), (sim.State.Ngay, sim.State.Ngay % 8));   // ngày trong bản lưu vẫn đếm liền
    }

    /// <summary>Câu 9 ở mục 11 của GDD.md: cây chín nằm chờ, cây non trả lại hạt, không ai mất gì.</summary>
    [Fact]
    public void New_season_gives_young_plants_back_as_seeds_and_keeps_ripe_ones()
    {
        Simulation sim = Simulation.NewGame(Load());
        const int seeds = 5;
        sim.State.NguoiChoi.TuiList[sim.State.NguoiChoi.TuiList.FindIndex(s => s.Mon == "hat_ngo")] = new SoHang("hat_ngo", seeds);
        sim.State.RuongList.Add(new TrangThaiRuong(Plot, "ngo", lon: 2, daTuoi: false));
        sim.State.RuongList.Add(new TrangThaiRuong(new Tile(14, 14), "ngo", lon: 1, daTuoi: false));
        SleepUntil(sim, "ha");
        Assert.Equal((Plot, 2), (Assert.Single(sim.State.Ruong).O, sim.State.Ruong[0].Lon));
        Assert.Equal(seeds + 1, sim.State.NguoiChoi.Tui.Single(s => s.Mon == "hat_ngo").So);
        StateCheck.Run(Load(), sim.State);
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(new Simulation(Load(), GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()))).Snapshot()));

        sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gat, sim.PressE());                              // gặt được dù đã trái mùa
        Assert.Contains(sim.State.Dong, d => d.Mon == "ngo");
    }

    [Fact]
    public void A_full_bag_leaves_the_seed_on_the_ground()
    {
        GameData data = Load();
        Simulation sim = Simulation.NewGame(data);
        int slot = sim.State.NguoiChoi.TuiList.FindIndex(s => s.Mon == "hat_ngo");
        sim.State.NguoiChoi.TuiList[slot] = new SoHang("hat_ngo", data.CanBang.Tui.MoiLoai);
        sim.State.RuongList.Add(new TrangThaiRuong(Plot, "ngo", lon: 1, daTuoi: false));
        SleepUntil(sim, "ha");
        Assert.Equal((Plot, "hat_ngo", 1), sim.State.Dong.Where(d => d.Mon == "hat_ngo").Select(d => (d.O, d.Mon, d.So)).Single());
    }

    [Fact]
    public void Seeds_wait_for_their_season()
    {
        Simulation sim = Simulation.NewGame(Load());
        SleepUntil(sim, "ha");
        sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
        Assert.Equal(Result.SAI_MUA, sim.Execute(new Interact()));
        sim.State.NguoiChoi.TuiList.Add(new SoHang("hat_rau", 1));
        sim.Execute(new SelectItem("hat_ngo"));                               // đang chọn hạt trái mùa thì gieo hạt đúng mùa
        Assert.Equal(RuleIds.Gieo, sim.PressE());
        Assert.Equal("rau", Assert.Single(sim.State.Ruong).Cay);
    }

    [Fact]
    public void Cut_greens_grow_again_until_the_season_ends()
    {
        Simulation sim = Simulation.NewGame(Load());
        SleepUntil(sim, "ha");
        sim.State.RuongList.Add(new TrangThaiRuong(Plot, "rau", lon: 2, daTuoi: false));
        Cut(sim);
        Assert.Equal((1, false), (sim.State.Ruong[0].Lon, sim.State.Ruong[0].DaTuoi));
        sim.State.Ruong[0].DaTuoi = true;
        sim.Execute(new Sleep());
        Assert.Equal(2, sim.State.Ruong[0].Lon);                              // một đêm sau lại cắt được
        SleepUntil(sim, "xuan");
        Cut(sim);
        Assert.Empty(sim.State.Ruong);

        static void Cut(Simulation sim)
        {
            sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
            Assert.Equal(RuleIds.Gat, sim.PressE());
            sim.State.DongList.Clear();                                       // để lần sau phím E không nhặt trước
        }
    }

    /// <summary>Hạt chỉ bán khi gieo ngay còn kịp chín. Chuyến cuối mùa thì bán sẵn hạt mùa sau.</summary>
    [Theory]
    [InlineData(2, true, false)]
    [InlineData(3, true, false)]    // ngô hai đêm: gieo ngày 3 thì sáng ngày 5 chín, vừa kịp
    [InlineData(4, false, true)]    // chuyến cuối mùa xuân
    [InlineData(6, false, true)]
    [InlineData(8, true, false)]    // chuyến cuối mùa hạ, hết vòng thì lại sang xuân
    public void Boat_sells_only_seeds_that_can_still_ripen(int day, bool corn, bool greens)
    {
        Dictionary<string, string> files = TradeTests.AddBoat(Files(TwoRegions.Files()), "2, 3, 4], \"ha\": [2, 4");
        files[Boat] = files[Boat].Replace("\"hat_ngo\": 2", "\"hat_ngo\": 2, \"hat_rau\": 1");
        Simulation sim = TradeTests.AtThePier(day, money: 100, GameData.Load(files));
        Assert.True(sim.BoatIsHere);
        Assert.Equal(corn, sim.Check(new BuyItem("hat_ngo", 1)) != Result.KHONG_CO_GI);
        Assert.Equal(greens, sim.Check(new BuyItem("hat_rau", 1)) != Result.KHONG_CO_GI);
    }

    [Theory]
    [InlineData(Weather, "[\"xuan\", \"ha\"]", "[]", "cac_mua")]
    [InlineData(Weather, "[\"xuan\", \"ha\"]", "[\"xuan\", \"xuan\"]", "cac_mua")]
    [InlineData(Weather, "[\"xuan\", \"ha\"]", "[\"xuan\", \"mua_he\"]", "cac_mua[1]")]
    [InlineData(Greens, "[\"ha\"]", "[\"dong\"]", "mua")]                    // không mùa nào của nó có trong game
    [InlineData(Greens, "\"moc_lai_sau\": 1", "\"moc_lai_sau\": 3", "moc_lai_sau")]
    [InlineData(Greens, "\"so_dem_chin\": 2", "\"so_dem_chin\": 9", "so_dem_chin")]
    public void Wrong_seasons_are_refused(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = Files();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    /// <summary>Mùa đông ruộng nước rút cạn: cua đi, trồng được cây cạn và phải tưới. Có nước lại thì về như cũ, không ai mất gì.</summary>
    [Fact]
    public void Flooded_field_dries_up_in_winter_and_fills_again()
    {
        GameData data = GameData.Load(RealData.Files());
        Simulation sim = Simulation.NewGame(data);
        BanDo map = data.BanDo[sim.Region.BanDo];
        Tile[] paddies = [.. map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => data.GroundOf(map.Nen[t.Y][t.X]).Ngap)];
        SleepUntil(sim, "thu");
        sim.State.RuongList.Clear();
        sim.State.RuongList.Add(new TrangThaiRuong(paddies[0], "lua", data.Cay["lua"].SoDemChin, daTuoi: false));
        SleepUntil(sim, "dong");
        Assert.All(paddies, t => Assert.False(sim.Map.GroundAt(t).Ngap));
        Assert.All(paddies, t => Assert.Null(sim.Map.ResourceAt(t)));
        Assert.Equal("lua", Assert.Single(sim.State.Ruong).Cay);              // lúa chín vẫn chờ gặt
        Check();

        sim.State.NguoiChoi.TuiList.Add(new SoHang("hat_ca_chua", 2));
        sim.State.DongList.Clear();
        Tile plot = paddies.First(t => t != paddies[0] && sim.Map.IsWalkable(new Tile(t.X, t.Y - 1)));
        sim.PutPlayer(plot.X, plot.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gieo, sim.PressE());
        Assert.Equal(RuleIds.Tuoi, sim.PressE());
        TrangThaiRuong tomato = sim.State.Ruong.Single(c => c.O == plot);
        sim.State.RuongList.Add(new TrangThaiRuong(paddies[^1], "ca_chua", data.Cay["ca_chua"].SoDemChin, daTuoi: false));
        Check();

        int seeds = sim.State.NguoiChoi.Tui.Single(s => s.Mon == "hat_ca_chua").So;
        while (sim.Season == "dong") (tomato.Lon, _) = (1, sim.Execute(new Sleep()));
        Assert.All(paddies, t => Assert.True(sim.Map.GroundAt(t).Ngap));
        Assert.Contains(paddies, t => sim.Map.ResourceAt(t) != null);         // cua lại về
        Assert.DoesNotContain(sim.State.Ruong, c => c.O == plot);
        Assert.Equal(seeds + 1, sim.State.NguoiChoi.Tui.Single(s => s.Mon == "hat_ca_chua").So);
        Assert.Contains(sim.State.Ruong, c => c.O == paddies[^1]);            // cà chua chín chờ hái dù ruộng đã ngập
        Check();

        void Check() => StateCheck.Run(data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
    }

    /// <summary>Câu có <c>trong_mua</c> thì đếm ngày trong mùa, nên năm sau tới đúng hôm ấy lại được nghe.</summary>
    [Fact]
    public void Seasonal_lines_come_back_every_year()
    {
        Dictionary<string, string> files = RealData.Files();
        GameData data = GameData.Load(files);
        int year = data.ThoiTiet.SoNgayMotMua * data.ThoiTiet.CacMua.Count;
        Simulation sim = Simulation.NewGame(data);
        bool Tells(int day)
        {
            sim.State.Ngay = day;
            TrangThaiDanLang elder = sim.State.DanLang.Single(v => v.Loai == "ba_to");
            sim.PutPlayer(elder.O.X, elder.O.Y + 1, Huong.Len);
            return sim.TalkHere()!.Lines.Contains("cuoi_xuan");
        }
        Assert.Equal([false, true, false, true], new[] { 12, 13, year + 12, year + 13 }.Select(Tells));

        files["data/dan_lang/ba_to.json"] = files["data/dan_lang/ba_to.json"].Replace("\"trong_mua\": \"xuan\", \"tu_ngay\": 13, \"den_ngay\": 13", "\"trong_mua\": \"xuan\", \"tu_ngay\": 15, \"den_ngay\": 16");
        Assert.Throws<DataException>(() => GameData.Load(files));
    }

    [Theory]
    [InlineData("{\"dong\": \"ruong\"}", "{\"dong\": \"khong_co\"}")]
    [InlineData("{\"dong\": \"ruong\"}", "{\"mua_ret\": \"ruong\"}")]
    [InlineData("{\"dong\": \"ruong\"}", "{\"dong\": \"song\"}")]           // sang mùa mà không đi được nữa thì có người kẹt
    public void Ground_may_only_change_how_wet_it_is(string find, string replace)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(find, files["data/o_dat.json"]);
        files["data/o_dat.json"] = files["data/o_dat.json"].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.Key.Contains("theo_mua"));
    }

    [Fact]
    public void Every_season_has_a_name_and_a_greeting()
    {
        Dictionary<string, string> files = Files();
        files[Text] = files[Text].Replace("\"mua.ha\"", "\"mua.khac\"");
        Assert.Contains(Assert.Throws<DataException>(() => DisplayData.Load(files, GameData.Load(files))).Errors, e => e.Key == "mua.ha");
    }

    private static void SleepUntil(Simulation sim, string season)
    {
        while (sim.Season != season) sim.Execute(new Sleep());
    }

    private static GameData Load() => GameData.Load(Files());

    private static Dictionary<string, string> Files(Dictionary<string, string>? on = null)
    {
        Dictionary<string, string> files = on ?? TestWorld.Files();
        files[Weather] = "{\"so_ngay_mot_mua\": " + DaysInSeason + ", \"cac_mua\": [\"xuan\", \"ha\"], \"ngay_mua\": {}}";
        files[Greens] = """{"id": "rau", "hat": "hat_rau", "mua": ["ha"], "so_dem_chin": 2, "moc_lai_sau": 1, "ra": {"trung": 2}}""";
        files["data/ca.json"] = files["data/ca.json"].Replace("[\"xuan\"]", "[\"xuan\", \"ha\"]");
        files["data/mon.json"] = files["data/mon.json"].Replace("\n]", ",\n{\"id\": \"hat_rau\", \"loai\": \"do_nhe\"}\n]");
        files["data/mau_tam.json"] = files["data/mau_tam.json"].Replace("\"mon.trung\"", "\"mon.hat_rau\": \"#47291B\", \"mon.trung\"");
        files[Text] = files[Text].Replace("\"mua.xuan\"", "\"mon.hat_rau\": \"Hạt rau\", \"mua.ha\": \"Hạ\", \"tin.sang_mua.ha\": \"Sang hạ\", \"mua.xuan\"");
        return files;
    }
}
