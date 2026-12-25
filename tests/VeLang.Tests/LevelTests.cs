using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Đầu việc M2-T6: cấp làng. Cấp 2 cần một hộ mới và hai nhà tranh, và mở ra chuồng gà.</summary>
public class LevelTests
{
    private const string Levels = "data/cap_lang.json", Coop = "data/cong_trinh/chuong_ga.json", Balance = "data/can_bang.json";
    private static readonly GameData Data = GameData.Load(AddLevels(TestWorld.Files()));
    private static readonly PlaceBuilding NewCoop = new("chuong_ga", new Tile(20, 19));

    [Fact]
    public void New_village_is_level_one_and_knows_what_it_lacks()
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.Equal(1, sim.Level);
        LevelGap next = sim.NextLevel!;
        Assert.Equal(("xom_dong", 1), (next.LevelId, next.Households));
        Assert.Equal([KeyValuePair.Create("nha_tranh", 2)], next.Buildings);
    }

    [Fact]
    public void Village_levels_up_in_the_morning_and_only_once()
    {
        Simulation sim = Simulation.NewGame(Data);
        AddHouse(sim, 50, new Tile(3, 6), nights: 2);
        AddHouse(sim, 51, new Tile(3, 14), nights: 1);     // đêm nay mới xong
        Assert.Equal((1, 1), (sim.NextLevel!.Households, sim.NextLevel.Buildings["nha_tranh"]));
        sim.Execute(new Sleep());                          // nhà thứ hai xong và chú Kha về cùng một sáng
        IReadOnlyList<IGameEvent> events = sim.DrainEvents();
        Assert.Contains(new VillageLevelUp("lang_chinh", 2), events);
        Assert.Equal(2, sim.Level);
        Assert.Null(sim.NextLevel);
        sim.Execute(new Sleep());
        Assert.DoesNotContain(sim.DrainEvents(), e => e is VillageLevelUp);
    }

    [Fact]
    public void Houses_without_people_are_not_enough()
    {
        Dictionary<string, string> files = AddLevels(TestWorld.Files());
        files[Levels] = files[Levels].Replace("\"ho_moi\": 1", "\"ho_moi\": 2");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        AddHouse(sim, 50, new Tile(3, 6), nights: 2);
        AddHouse(sim, 51, new Tile(3, 14), nights: 2);
        sim.Execute(new Sleep());                          // chỉ có mình chú Kha về
        Assert.Equal(1, sim.Level);
        Assert.Equal((1, 0), (sim.NextLevel!.Households, sim.NextLevel.Buildings.Count));
    }

    [Fact]
    public void Building_waits_for_its_level()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.CongTrinh[1].TonKho!["go"] = 50;
        sim.State.CongTrinh[1].TonKho!["rom"] = 20;
        Assert.Equal(Result.CHUA_DU_CAP, sim.Execute(NewCoop));
        AddHouse(sim, 50, new Tile(3, 6), nights: 2);
        AddHouse(sim, 51, new Tile(3, 14), nights: 2);
        sim.Execute(new Sleep());
        Assert.Equal(Result.OK, sim.Execute(NewCoop));
    }

    [Theory]
    [InlineData(Levels, "\"xom_hoang\", \"ho_moi\": 0", "\"xom_hoang\", \"ho_moi\": 1", "[0].ho_moi")]
    [InlineData(Levels, "\"ho_moi\": 1", "\"ho_moi\": -1", "[1].ho_moi")]
    [InlineData(Levels, "\"nha_tranh\"", "\"x\"", "[1].cong_trinh.x")]
    [InlineData(Levels, "\"nha_tranh\"", "\"chuong_ga\"", "[1].cong_trinh.chuong_ga")]        // chính cấp 2 mới mở
    [InlineData(Levels, "\"nha_tranh\"", "\"nha_nguoi_choi\"", "[1].cong_trinh.nha_nguoi_choi")]   // không tự dựng được
    [InlineData(Coop, "\"cap_lang\": 2", "\"cap_lang\": 3", "cap_lang")]
    public void Bad_level_is_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = AddLevels(TestWorld.Files());
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    internal static Dictionary<string, string> AddLevels(Dictionary<string, string> files)
    {
        files[Levels] =
            """
            [{"id": "xom_hoang", "ho_moi": 0, "cong_trinh": {}}, {"id": "xom_dong", "ho_moi": 1, "cong_trinh": {"nha_tranh": 2}}]
            """;
        files[Coop] = files[Coop].Replace("\"cap_lang\": 1", "\"cap_lang\": 2");
        files[Balance] = files[Balance].Replace("[\"nha_tranh\"]", "[\"nha_tranh\", \"chuong_ga\"]");
        return files;
    }

    private static void AddHouse(Simulation sim, int id, Tile at, int nights)
    {
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(id, "nha_tranh", at, nights));
        sim.State.IdKe = Math.Max(sim.State.IdKe, id + 1);
        sim.Map.Refresh();
    }
}
