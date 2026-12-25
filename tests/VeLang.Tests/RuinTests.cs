using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T4: dọn nền nhà hoang từng nhát, từng lớp.</summary>
public class RuinTests
{
    private const string RuinFile = "data/nen_hoang/nen_thu.json", Map = "data/ban_do/lang_cu_m1.json", Items = "data/mon.json";

    /// <summary>Nền rộng 3 × 2 ở (3, 14), một lớp 2 nhát rồi một lớp 3 nhát, dưới cùng là viên gạch hoa.</summary>
    private static readonly Tile Ruin = new(3, 14), Side = new(4, 13);

    [Fact]
    public void Each_layer_takes_its_hits_and_drops_its_goods_at_the_feet()
    {
        Simulation sim = AtTheRuin();
        Assert.Equal((0, 2), (sim.Map.Ruins[0].Lop, sim.Map.Ruins[0].HitsLeft));
        Assert.Equal(RuleIds.DonNen, sim.PressE());
        Assert.Empty(sim.State.Dong);
        Assert.Equal((0, 1), (sim.Map.Ruins[0].Lop, sim.Map.Ruins[0].HitsLeft));
        sim.PressE();
        Assert.Equal([("rom", 8, Side)], Piles(sim));
        Assert.Equal((1, 3), (sim.Map.Ruins[0].Lop, sim.Map.Ruins[0].HitsLeft));
        Assert.Contains(new RuinLayerCleared(Ruin, 0, null), sim.DrainEvents());

        for (int i = 0; i < 3; i++) Assert.Equal(RuleIds.DonNen, sim.PressE());
        Assert.Equal([("rom", 8, Side), ("go", 20, Side), ("gach_hoa", 1, Side)], Piles(sim));
        Assert.Contains(new RuinLayerCleared(Ruin, 1, "gach_hoa"), sim.DrainEvents());
        Assert.Empty(sim.Map.Ruins);
        for (int i = 0; i < 3; i++) sim.PressE();      // rơm đầy tay, rồi món đồ cũ vào túi
        Assert.Contains(new SoHang("gach_hoa", 1), sim.State.NguoiChoi.Tui);
    }

    [Fact]
    public void Half_done_layer_is_still_there_the_next_day()
    {
        Simulation sim = AtTheRuin(data: Load(overnight: true));
        sim.PressE();
        sim.Execute(new Sleep());
        Assert.Equal((0, 1), (sim.Map.Ruins[0].Lop, sim.Map.Ruins[0].Nhat));
        sim.PutPlayer(Side.X, Side.Y, Huong.Xuong);
        Assert.Equal(RuleIds.DonNen, sim.PressE());    // làm dở hôm qua thì hôm nay làm tiếp được ngay
        Assert.Equal(1, sim.Map.Ruins[0].Lop);
    }

    [Fact]
    public void Next_layer_waits_for_morning()
    {
        Simulation sim = AtTheRuin(data: Load(overnight: true));
        for (int i = 0; i < 2; i++) sim.PressE();
        sim.State.DongList.Clear();
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.DE_QUA_DEM, sim.Execute(new Interact()));
        sim.Execute(new Sleep());
        sim.PutPlayer(Side.X, Side.Y, Huong.Xuong);
        for (int i = 0; i < 3; i++) Assert.Equal(RuleIds.DonNen, sim.PressE());
        Assert.Empty(sim.Map.Ruins);
    }

    [Fact]
    public void Ruin_blocks_people_and_houses_until_it_is_gone()
    {
        Simulation sim = AtTheRuin();
        OrderedDictionary<string, int> stock = sim.State.CongTrinhList[1].TonKho!;
        (stock["go"], stock["rom"]) = (60, 40);
        PlaceBuilding house = new("nha_tranh", new Tile(3, 14));
        Assert.False(sim.Map.IsWalkable(new Tile(5, 15)));
        Assert.True(sim.Map.IsWalkable(new Tile(6, 15)));
        Assert.Equal(Result.VUONG, sim.Check(house));
        for (int i = 0; i < 5; i++) sim.PressE();
        Assert.True(sim.Map.IsWalkable(new Tile(5, 15)));
        Assert.Equal(Result.OK, sim.Check(house));     // hàng rơi ở ngoài nền
        sim.Execute(house);
        Simulation again = new(Load(), GameStateJson.FromJson(GameStateJson.ToJson(sim.State)));
        Assert.Empty(again.Map.Ruins);
    }

    /// <summary>Nền cũ dọn xong rồi mà dữ liệu mới bớt lớp, hoặc lớp đang dở mà dữ liệu mới bớt nhát, thì vẫn chơi tiếp được.</summary>
    [Fact]
    public void Progress_survives_smaller_numbers()
    {
        Simulation sim = AtTheRuin();
        sim.State.First.NenHoangList.Add(new TienDoNen(Ruin, 1, 7, 0));
        sim = new Simulation(Load(), sim.State);
        Assert.Equal(1, sim.Map.Ruins[0].HitsLeft);
        sim.PressE();
        Assert.Empty(sim.Map.Ruins);
        sim.State.First.NenHoangList[0] = new TienDoNen(Ruin, 9, 0, 0);
        StateCheck.Run(Load(), sim.State);
        Assert.Empty(new Simulation(Load(), sim.State).Map.Ruins);
    }

    [Theory]
    [InlineData(RuinFile, "\"nhat\": 2", "\"nhat\": 0", "lop[0].nhat")]
    [InlineData(RuinFile, "{\"rom\": 8}", "{\"x\": 8}", "lop[0].ra.x")]
    [InlineData(RuinFile, "[3, 2]", "[3, 0]", "kich_thuoc")]
    [InlineData(Map, "\"do_cu\": \"gach_hoa\"", "\"do_cu\": \"go\"", "nen_hoang[0].do_cu")]
    [InlineData(Map, "\"do_cu\": \"gach_hoa\"", "\"do_cu\": \"x\"", "nen_hoang[0].do_cu")]
    [InlineData(Map, "\"loai\": \"nen_thu\"", "\"loai\": \"x\"", "nen_hoang[0].loai")]
    [InlineData(Map, "\"o\": [3, 14]", "\"o\": [12, 14]", "nen_hoang[0].o")]     // đè lên ruộng
    [InlineData(Map, "\"o\": [3, 14]", "\"o\": [9, 7]", "nen_hoang[0].o")]       // đè lên nhà
    [InlineData(Map, "\"o\": [3, 14]", "\"o\": [3, 23]", "nen_hoang[0].o")]      // thò ra ngoài
    public void Bad_ruins_are_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = Files();
        Assert.Equal(2, files[file].Split(find).Length); // chỗ sửa phải có đúng một
        files[file] = files[file].Replace(find, replace);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Contains(e.Errors, x => (x.File, x.Key) == (file, key));
    }

    [Fact]
    public void Ruin_that_nobody_can_reach_is_reported()
    {
        Dictionary<string, string> files = Files();
        string[] rows = files[Map].ReplaceLineEndings("\n").Split('\n');
        int top = Array.FindIndex(rows, r => r.Contains("\"nen\":")) + 1;
        foreach ((int y, string wall) in (ReadOnlySpan<(int, string)>)[(13, "BBBBB"), (14, "B...B"), (15, "B...B"), (16, "BBBBB")])
            rows[top + y] = rows[top + y].Remove(5 + 2, wall.Length).Insert(5 + 2, wall);   // năm ký tự đầu là lề và dấu nháy
        files[Map] = string.Join('\n', rows);
        DataException e = Assert.Throws<DataException>(() => GameData.Load(files));
        Assert.Equal([(Map, "nen_hoang[0].o")], e.Errors.Select(x => (x.File, x.Key)));
    }

    [Theory]
    [InlineData("\"o\":[3,14]", "\"o\":[4,14]")]
    [InlineData("\"nhat\":1", "\"nhat\":-1")]
    public void Save_with_wrong_ruins_is_refused(string find, string replace)
    {
        Simulation sim = AtTheRuin();
        sim.PressE();
        string save = GameStateJson.ToJson(sim.State);
        Assert.Equal(2, save.Split(find).Length); // chỗ sửa phải có đúng một
        Assert.Throws<InvalidStateException>(() => StateCheck.Run(Load(), GameStateJson.FromJson(save.Replace(find, replace))));
    }

    /// <summary>Thế giới nhỏ có thêm một nền hoang, dùng chung với ván bấm bừa.</summary>
    internal static Dictionary<string, string> AddRuin(Dictionary<string, string> files, bool overnight = false)
    {
        files[Map] = files[Map].Replace("\"diem_nghi\"", "\"nen_hoang\": [{\"loai\": \"nen_thu\", \"o\": [3, 14], \"do_cu\": \"gach_hoa\"}],\n  \"diem_nghi\"");
        files[Items] = files[Items].Replace("{\"id\": \"hat_ngo\"", "{\"id\": \"gach_hoa\", \"loai\": \"do_nhe\"},\n  {\"id\": \"hat_ngo\"");
        files[RuinFile] =
            $$$"""
            {
              "id": "nen_thu",
              "kich_thuoc": [3, 2],
              "qua_dem": {{{(overnight ? "true" : "false")}}},
              "lop": [
                {"id": "co_dai", "nhat": 2, "ra": {"rom": 8}},
                {"id": "da_vun", "nhat": 3, "ra": {"go": 20}}
              ]
            }
            """;
        return files;
    }

    private static Dictionary<string, string> Files(bool overnight = false) => AddRuin(TestWorld.Files(), overnight);

    private static GameData Load(bool overnight = false) => GameData.Load(Files(overnight));

    /// <summary>Ván mới, người chơi đứng ngay trên nền hoang và quay mặt xuống.</summary>
    private static Simulation AtTheRuin(GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Load());
        sim.PutPlayer(Side.X, Side.Y, Huong.Xuong);
        return sim;
    }

    private static IEnumerable<(string, int, Tile)> Piles(Simulation sim) => sim.State.Dong.Select(d => (d.Mon, d.So, d.O));
}
