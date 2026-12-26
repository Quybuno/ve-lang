using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>
/// Bà Tơ ra tận cửa đón hộ mới. Nhà bà ở (32, 3), cửa (33, 6). Nhà mới ở (1, 4), cửa (2, 7), cách lối vào (0, 11) sáu ô,
/// nên người mới bao giờ cũng tới trước và phải chờ.
/// </summary>
public class WelcomeTests
{
    private const string House = "nha_tranh", Coop = "chuong_ga", BaTo = "data/dan_lang/ba_to.json", Kha = "data/dan_lang/chu_kha.json", Balance = "data/can_bang.json";
    private static readonly GameData Data = GameData.Load(Files());
    private static readonly Tile Door = new(2, 7), Beside = new(3, 7);

    [Fact]
    public void Newcomer_waits_at_the_door_until_she_comes_and_they_talk()
    {
        Simulation sim = MorningOfArrival(new Tile(1, 4));
        (TrangThaiDanLang elder, TrangThaiDanLang kha) = (sim.State.DanLang[0], sim.State.DanLang[1]);
        sim.Wait(500);
        Assert.Equal((Door, true, null), (kha.O, kha.MoiVe, kha.NoiChuyen));

        WaitFor(sim, () => kha.NoiChuyen != null);
        Assert.Equal((Door, Beside), (kha.O, elder.O));
        StateCheck.Run(Data, sim.State);
        sim.Wait(Data.CanBang.GreetingSteps - 1);
        Assert.Equal((Door, Beside, true), (kha.O, elder.O, kha.MoiVe));
        sim.Wait(2);
        Assert.Equal((false, null, null), (kha.MoiVe, kha.NoiChuyen, elder.NoiChuyen));

        // Chào xong thì ai về việc nấy.
        sim.Wait(3000);
        Assert.Equal(new Tile(29, 8), elder.O);
        Assert.Equal(new Tile(18, 10), kha.O);
    }

    [Fact]
    public void Two_households_are_welcomed_one_after_the_other()
    {
        Simulation sim = MorningOfArrival(new Tile(1, 4), new Tile(1, 14));
        TrangThaiDanLang[] guests = [.. sim.State.DanLang.Skip(1)];
        Assert.Equal(2, guests.Length);
        List<string> welcomed = [];
        WaitFor(sim, () =>
        {
            TrangThaiDanLang[] talking = [.. guests.Where(g => g.NoiChuyen != null)];
            Assert.True(talking.Length <= 1);
            foreach (TrangThaiDanLang g in talking)
                if (!welcomed.Contains(g.Loai)) welcomed.Add(g.Loai);
            return guests.All(g => !g.MoiVe);
        });
        Assert.Equal(guests.Select(g => g.Loai).Order(), welcomed.Order());
    }

    [Fact]
    public void House_moved_while_waiting_is_where_they_meet()
    {
        Simulation sim = MorningOfArrival(new Tile(1, 4));
        TrangThaiDanLang kha = sim.State.DanLang[1];
        sim.Wait(500);
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(kha.Nha, new Tile(8, 13))));
        WaitFor(sim, () => kha.NoiChuyen != null);
        Assert.Equal((new Tile(9, 16), new Tile(10, 16)), (kha.O, sim.State.DanLang[0].O));
    }

    /// <summary>Bà bị vây kín trong góc thì người mới vào nhà luôn, không đứng chờ tới tối.</summary>
    [Fact]
    public void Nobody_waits_for_someone_who_cannot_come()
    {
        Simulation sim = MorningOfArrival(new Tile(1, 4));
        VillagerSystem.PutAt(sim.State.DanLang[0], new Tile(35, 2));
        foreach (Tile o in (Tile[])[new(31, 7), new(28, 3)]) sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, House, o, 2));
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, Coop, new Tile(33, 6), 1));
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, Coop, new Tile(28, 2), 1));
        sim.Map.Refresh();
        Assert.False(Paths.DistancesFrom(new Tile(35, 2), sim.Map.IsWalkable).ContainsKey(Beside));
        sim.Wait(6 * 24 + 40);
        Assert.False(sim.State.DanLang[1].MoiVe);
    }

    [Theory]
    [InlineData(500)]    // đang chờ
    [InlineData(1000)]   // đang nói chuyện
    public void Saving_in_the_middle_changes_nothing(int steps)
    {
        Simulation played = MorningOfArrival(new Tile(1, 4));
        played.Wait(steps);
        Assert.Equal(steps == 1000, played.State.DanLang[1].NoiChuyen != null);
        GameState saved = GameStateJson.FromJson(GameStateJson.ToJson(played.Snapshot()));
        StateCheck.Run(Data, saved);
        Simulation loaded = new(Data, saved);
        foreach (Simulation sim in (Simulation[])[played, loaded]) sim.Wait(2000);
        Assert.Equal(GameStateJson.ToJson(played.State), GameStateJson.ToJson(loaded.State));
        Assert.False(loaded.State.DanLang[1].MoiVe);
    }

    [Theory]
    [InlineData(Kha, "\"id\": \"chu_kha\",", "\"id\": \"chu_kha\", \"don_nguoi_moi\": true,", "don_nguoi_moi")]   // hai người cùng ra đón
    [InlineData(Balance, "\"giay_don_nguoi\": 8", "\"giay_don_nguoi\": 0", "dan_lang.giay_don_nguoi")]
    [InlineData(Balance, "[\"16:30\", \"18:30\"]", "[\"18:30\", \"16:30\"]", "gio_khoi_bep")]
    [InlineData(Balance, "[\"16:30\", \"18:30\"]", "[\"05:30\", \"18:30\"]", "gio_khoi_bep")]
    [InlineData(Balance, "[\"16:30\", \"18:30\"]", "[\"16:30\"]", "gio_khoi_bep")]
    public void Bad_numbers_are_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = Files();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    [Theory]
    [InlineData("chao.chu_kha")]
    [InlineData("dap.co_may")]
    public void Every_greeting_needs_words(string key)
    {
        DataException e = Assert.Throws<DataException>(() => DisplayData.Load(Files(), Data));
        Assert.Contains(e.Errors, error => error.Key == key);
    }

    private static Dictionary<string, string> Files()
    {
        Dictionary<string, string> files = PeopleTests.AddPeople(TestWorld.Files());
        files[BaTo] = files[BaTo].Replace("{\"id\": \"ba_to\",", "{\"id\": \"ba_to\", \"don_nguoi_moi\": true,");
        return files;
    }

    /// <summary>06:00 của ngày mà mỗi căn nhà này đón một hộ. Có sẵn chuồng gà nên cả hai người đều về được.</summary>
    private static Simulation MorningOfArrival(params Tile[] houses)
    {
        Simulation sim = Simulation.NewGame(Data);
        foreach (Tile o in houses) sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, House, o, 2));
        sim.Map.Refresh();
        sim.Execute(new Sleep());
        sim.DrainEvents();
        return sim;
    }

    private static void WaitFor(Simulation sim, Func<bool> happened)
    {
        for (int i = 0; i < 6000; i++)
        {
            if (happened()) return;
            sim.Step(default);
        }
        Assert.Fail("Chờ mãi không thấy.");
    }
}
