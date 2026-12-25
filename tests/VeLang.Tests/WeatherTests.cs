using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T3: mưa, ruộng nước, tài nguyên mọc lại.</summary>
public class WeatherTests
{
    private const string Weather = "data/thoi_tiet.json", Ground = "data/o_dat.json", Resources = "data/tai_nguyen.json", Map = "data/ban_do/lang_cu_m1.json",
        Corn = "data/cay/ngo.json", Rice = "data/cay/lua.json";
    private static readonly Tile Tree = new(13, 3), Grass = new(21, 14), Plot = new(13, 14), Paddy = new(14, 14);

    [Fact]
    public void Rain_comes_on_the_written_days_of_every_season()
    {
        Simulation sim = Simulation.NewGame(Load(rain: "2, 14"));
        List<int> rainy = [];
        for (int day = 1; day <= 30; day++, sim.Execute(new Sleep()))
            if (sim.IsRaining) rainy.Add(day);
        Assert.Equal([2, 14, 16, 28, 30], rainy);
    }

    [Fact]
    public void Rain_waters_the_field()
    {
        Simulation sim = Simulation.NewGame(Load(rain: "2"));
        sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gieo, sim.PressE());
        sim.Execute(new Sleep());                          // ngày 1 nắng, chưa tưới
        Assert.Equal(0, sim.State.Ruong[0].Lon);
        sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
        Assert.Null(sim.PeekInteract());                   // ngày 2 mưa, khỏi tưới
        sim.Execute(new Sleep());
        Assert.Equal(1, sim.State.Ruong[0].Lon);
        sim.PutPlayer(Plot.X, Plot.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Tuoi, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Rice_grows_only_in_flooded_fields_and_needs_no_watering()
    {
        Simulation sim = Simulation.NewGame(Load(paddy: true));
        sim.State.NguoiChoi.TuiList.Add(new SoHang("ma_lua", 5));
        sim.Execute(new SelectItem("ma_lua"));
        foreach (Tile t in (Tile[])[Plot, Paddy])          // đang chọn mạ, nhưng ruộng cạn thì vẫn gieo ngô
        {
            sim.PutPlayer(t.X, t.Y - 1, Huong.Xuong);
            Assert.Equal(RuleIds.Gieo, sim.PressE());
        }
        Assert.Equal(["ngo", "lua"], sim.State.Ruong.Select(r => r.Cay));
        Assert.Null(sim.PeekInteract());
        for (int i = 0; i < 2; i++) sim.Execute(new Sleep());
        Assert.Equal([0, 2], sim.State.Ruong.Select(r => r.Lon));
        sim.PutPlayer(Paddy.X, Paddy.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gat, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Flooded_field_without_rice_says_so()
    {
        Simulation sim = Simulation.NewGame(Load(paddy: true));
        sim.PutPlayer(Paddy.X, Paddy.Y - 1, Huong.Xuong);
        Assert.Equal(Result.HET_HAT, sim.Execute(new Interact()));
    }

    [Fact]
    public void Trees_grow_back_after_the_written_nights()
    {
        Simulation sim = Simulation.NewGame(Load(tree: "\"so_dem\": 3"));
        Gather(sim, Tree);
        sim.PressE();                                      // nhặt gỗ đi cho trống chỗ
        for (int night = 1; night <= 3; night++)
        {
            Assert.Null(sim.Map.ResourceAt(Tree));
            Assert.True(sim.Map.IsWalkable(Tree));
            sim.Execute(new Sleep());
        }
        Assert.Equal("cay_go", sim.Map.ResourceAt(Tree)?.Id);
        Assert.False(sim.Map.IsWalkable(Tree));
        Assert.Empty(sim.State.DaLay);
        Gather(sim, Tree);                                 // lại chặt được, và lại tính từ đầu
        Assert.Equal([new TaiNguyenDaLay(Tree, 4)], sim.State.DaLayList);
    }

    [Fact]
    public void Some_resources_come_back_only_after_rain()
    {
        Simulation sim = Simulation.NewGame(Load(rain: "3", grass: "\"sau_mua\": true"));
        Gather(sim, Grass);
        sim.PressE();
        for (int i = 0; i < 2; i++) sim.Execute(new Sleep());
        Assert.Null(sim.Map.ResourceAt(Grass));            // ngày 1, 2 nắng
        sim.Execute(new Sleep());
        Assert.Equal("co_tranh", sim.Map.ResourceAt(Grass)?.Id);
    }

    [Fact]
    public void Nothing_grows_back_under_goods_or_buildings()
    {
        Simulation sim = Simulation.NewGame(Load(tree: "\"so_dem\": 1"));
        Gather(sim, Tree);                                 // gỗ còn nằm trên ô
        sim.Execute(new Sleep());
        Assert.Null(sim.Map.ResourceAt(Tree));

        sim.State.DongList.Clear();
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["rom"]) = (60, 40);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(10, 1 + 1))));
        sim.Execute(new Sleep());
        Assert.Null(sim.Map.ResourceAt(Tree));             // nhà phủ cột 10 tới 13
        sim.Execute(new MoveBuilding(sim.State.CongTrinh[^1].Id, new Tile(3, 6)));
        sim.Execute(new Sleep());
        Assert.NotNull(sim.Map.ResourceAt(Tree));
    }

    [Fact]
    public void Grass_never_grows_on_a_doorstep()
    {
        Simulation sim = Simulation.NewGame(Load(grass: "\"so_dem\": 1"));
        Tile door = new(22, 15);
        foreach (Tile t in (Tile[])[Grass, new(23, 14), door]) Gather(sim, t);
        sim.State.DongList.Clear();
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["rom"]) = (60, 40);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(21, 12))));
        sim.Execute(new Sleep());
        Assert.Null(sim.Map.ResourceAt(door));
        sim.Execute(new MoveBuilding(sim.State.CongTrinh[^1].Id, new Tile(3, 6)));
        sim.Execute(new Sleep());
        Assert.NotNull(sim.Map.ResourceAt(door));
    }

    /// <summary>Lũy tre chắn ngang làng, chừa một khoảng năm ô mà cây gỗ chiếm một. Nhà lấp bốn ô còn lại thì gốc cây cũ là lối đi cuối cùng.</summary>
    [Fact]
    public void Nothing_grows_back_in_the_way()
    {
        Dictionary<string, string> files = Files(tree: "\"so_dem\": 1");
        string[] rows = files[Map].ReplaceLineEndings("\n").Split('\n');
        int top = Array.FindIndex(rows, r => r.Contains("\"nen\"")) + 1;
        rows[top + 13] = "    \"BB....T" + new string('B', 29) + "~~~~\",";
        files[Map] = string.Join('\n', rows).Replace("\"diem_nghi\": [30, 9]", "\"diem_nghi\": [30, 20]");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        Tile gap = new(6, 13);
        Gather(sim, gap);
        sim.State.DongList.Clear();
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["rom"]) = (60, 40);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(2, 13))));
        for (int i = 0; i < 2; i++) sim.Execute(new Sleep());
        Assert.Null(sim.Map.ResourceAt(gap));
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(sim.State.CongTrinh[^1].Id, new Tile(3, 18))));
        sim.Execute(new Sleep());
        Assert.NotNull(sim.Map.ResourceAt(gap));
    }

    [Theory]
    [InlineData(Weather, "{}", "{\"xuan\": [15]}", "ngay_mua.xuan[0]")]
    [InlineData(Weather, "{}", "{\"xuan\": [0]}", "ngay_mua.xuan[0]")]
    [InlineData(Weather, "{}", "{\"mua_mua\": [1]}", "ngay_mua.mua_mua")]
    [InlineData(Weather, "14", "0", "so_ngay_mot_mua")]
    [InlineData(Resources, "\"di\": false, \"nen\": \"co\"", "\"di\": false, \"nen\": \"x\"", "[0].nen")]
    [InlineData(Resources, "{\"go\": 10}}", "{\"go\": 10}, \"moc_lai\": {}}", "[0].moc_lai")]
    [InlineData(Resources, "{\"go\": 10}}", "{\"go\": 10}, \"moc_lai\": {\"so_dem\": 0}}", "[0].moc_lai")]
    [InlineData(Resources, "{\"go\": 10}}", "{\"go\": 10}, \"moc_lai\": {\"so_dem\": 2, \"sau_mua\": true}}", "[0].moc_lai")]
    [InlineData(Corn, "\"so_dem_chin\"", "\"ngap\": true, \"so_dem_chin\"", "ngap")]
    public void Bad_weather_and_ground_are_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = TestWorld.Files();
        Assert.Equal(2, files[file].Split(find).Length); // chỗ sửa phải có đúng một
        files[file] = files[file].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(e.Errors, x => (x.File, x.Key) == (file, key));
    }

    [Theory]
    [InlineData("{\"o\":[13,3],\"ngay\":1}", "{\"o\":[12,3],\"ngay\":1}")]                                 // chỗ này không có gì để chặt
    [InlineData("{\"o\":[13,3],\"ngay\":1}", "{\"o\":[13,3],\"ngay\":1},{\"o\":[13,3],\"ngay\":1}")]
    public void Save_with_wrong_gathered_tiles_is_refused(string find, string replace)
    {
        GameData data = Load();
        Simulation sim = Simulation.NewGame(data);
        Gather(sim, Tree);
        string save = GameStateJson.ToJson(sim.State);
        Assert.Equal(2, save.Split(find).Length); // chỗ sửa phải có đúng một
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(data, GameStateJson.FromJson(save.Replace(find, replace))));
    }

    /// <summary>Đứng ngay dưới ô rồi chặt hoặc cắt.</summary>
    private static void Gather(Simulation sim, Tile t)
    {
        sim.PutPlayer(t.X, t.Y + 1, Huong.Len);
        Assert.Equal(sim.Map.ResourceAt(t)!.Viec, sim.PressE());
    }

    private static GameData Load(string? rain = null, string? tree = null, string? grass = null, bool paddy = false) =>
        GameData.Load(Files(rain, tree, grass, paddy));

    private static Dictionary<string, string> Files(string? rain = null, string? tree = null, string? grass = null, bool paddy = false)
    {
        Dictionary<string, string> files = TestWorld.Files();
        if (rain != null) files[Weather] = files[Weather].Replace("{}", $"{{\"xuan\": [{rain}]}}");
        if (tree != null) files[Resources] = files[Resources].Replace("{\"go\": 10}}", $"{{\"go\": 10}}, \"moc_lai\": {{{tree}}}}}");
        if (grass != null) files[Resources] = files[Resources].Replace("{\"rom\": 2}}", $"{{\"rom\": 2}}, \"moc_lai\": {{{grass}}}}}");
        if (!paddy) return files;
        // Cột thứ hai của ruộng thành ruộng nước, thêm cây lúa và mạ.
        files[Map] = files[Map].Replace(".............######", ".............#w####");
        files[Ground] = files[Ground].Replace("{\"ky_hieu\": \"B\"", "{\"ky_hieu\": \"w\", \"id\": \"ruong_nuoc\", \"di\": true, \"xay\": false, \"gieo\": true, \"ngap\": true},\n  {\"ky_hieu\": \"B\"");
        files["data/mon.json"] = files["data/mon.json"].Replace("{\"id\": \"hat_ngo\"", "{\"id\": \"ma_lua\", \"loai\": \"do_nhe\"},\n  {\"id\": \"hat_ngo\"");
        files[Rice] = files[Corn].Replace("\"id\": \"ngo\"", "\"id\": \"lua\"").Replace("\"hat_ngo\"", "\"ma_lua\"").Replace("\"so_dem_chin\"", "\"ngap\": true,\n  \"so_dem_chin\"");
        return files;
    }
}
