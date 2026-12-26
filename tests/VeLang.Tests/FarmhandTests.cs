using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đầu việc M3-T11 trên dữ liệu thật: bác Điền về làng, tưới và gặt đỡ người chơi.</summary>
public class FarmhandTests
{
    private const string Dien = "bac_dien", Granary = "kho_thoc", House = "nha_tranh";
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly Tile Corner = new(0, 0);

    [Fact]
    public void He_comes_only_when_there_is_a_granary_and_an_empty_house()
    {
        Simulation sim = Stocked();
        Build(sim, House);
        Build(sim, House);
        SleepDays(sim, 3);
        Assert.DoesNotContain(sim.State.DanLang, v => v.Loai == Dien);
        Build(sim, Granary);
        SleepDays(sim, 3);
        Assert.Contains(sim.State.DanLang, v => v.Loai == Dien);
    }

    /// <summary>Một căn nhà trống mà cả hai cùng về được thì cô Mây trước, để đàn gà có người trông đúng nhịp cũ.</summary>
    [Fact]
    public void Co_may_takes_the_house_first_when_both_could_come()
    {
        Simulation sim = Stocked();
        foreach (string id in (string[])[House, "chuong_ga", Granary]) Build(sim, id);
        SleepDays(sim, 3);
        Build(sim, House);
        SleepDays(sim, 2);
        Assert.Equal(["ba_to", "chu_kha", "co_may"], sim.State.DanLang.Select(v => v.Loai));
        Build(sim, House);
        SleepDays(sim, 2);
        Assert.Equal(Dien, sim.State.DanLang[^1].Loai);
    }

    [Fact]
    public void On_a_dry_day_the_whole_field_is_watered_before_eleven_and_one_tile_at_a_time()
    {
        Simulation sim = WithDien(raining: false);
        Tile[] field = Fields(sim, wet: false);
        Plant(sim, "ngo", grown: 0, field);
        while (sim.State.BuocTrongNgay < StepAt(11))
        {
            int before = sim.State.Ruong.Count(c => c.DaTuoi);
            sim.Step(default);
            Assert.InRange(sim.State.Ruong.Count(c => c.DaTuoi) - before, 0, 1);   // có giếng cũng không được thêm ô
        }
        Assert.True(sim.State.Ruong.All(c => c.DaTuoi));
        sim.Execute(new Sleep());
        Assert.All(sim.State.Ruong, c => Assert.Equal(1, c.Lon));
    }

    [Fact]
    public void Ripe_crops_are_harvested_and_carried_home_the_same_day()
    {
        Simulation sim = WithDien(raining: false);
        Tile[] dry = Fields(sim, wet: false)[..12], wet = Fields(sim, wet: true)[..6];
        Plant(sim, "ngo", Data.Cay["ngo"].SoDemChin, dry);
        Plant(sim, "lua", Data.Cay["lua"].SoDemChin, wet);
        int corn = sim.State.Total("ngo");
        while (sim.State.BuocTrongNgay < StepAt(17)) sim.Step(default);
        Assert.Empty(sim.State.Ruong);
        Assert.Equal(corn + dry.Length * Data.Cay["ngo"].Ra["ngo"], sim.State.Total("ngo"));
        Assert.DoesNotContain(sim.State.Dong, d => d.Mon == "ngo");
    }

    [Fact]
    public void On_a_rainy_day_he_harvests_but_does_not_water()
    {
        Simulation sim = WithDien(raining: true);
        Tile[] field = Fields(sim, wet: false);
        Plant(sim, "ngo", grown: 0, field[..6]);
        Plant(sim, "ngo", Data.Cay["ngo"].SoDemChin, field[6..12]);
        while (sim.State.BuocTrongNgay < StepAt(11)) sim.Step(default);
        Assert.Equal(field[..6].ToHashSet(), sim.State.Ruong.Select(c => c.O).ToHashSet());
        Assert.All(sim.State.Ruong, c => Assert.False(c.DaTuoi));
    }

    [Fact]
    public void He_never_sows_and_leaves_the_tile_the_player_is_working_on()
    {
        Simulation sim = WithDien(raining: false);
        Tile[] field = Fields(sim, wet: false);
        Plant(sim, "ngo", grown: 0, field[..2]);
        int seeds = sim.State.Total("hat_ngo");
        for (int i = 0; i < StepAt(11); i++)
        {
            sim.State.NguoiChoi.DangLam = new ViecDangLam(RuleIds.Tuoi, field[0], BuocLam: 0);   // làm mãi không xong
            sim.Step(default);
        }
        Assert.Equal([false, true], field[..2].Select(t => sim.State.Ruong.Single(c => c.O == t).DaTuoi));
        Assert.Equal((2, seeds), (sim.State.Ruong.Count, sim.State.Total("hat_ngo")));
    }

    [Fact]
    public void Free_time_is_spent_at_the_edge_of_the_field()
    {
        Simulation sim = WithDien(raining: false);
        Plant(sim, "ngo", grown: 0, Fields(sim, wet: false));
        HashSet<string> seen = [];
        while (sim.State.BuocTrongNgay < StepAt(11))
        {
            sim.Step(default);
            if (sim.PoseOf(DienIn(sim)) is not { } pose) continue;
            seen.Add(pose.Kind);
            if (pose.Kind == RuleIds.ChamRuong) Assert.False(sim.Map.GroundAt(DienIn(sim).O).Gieo);
        }
        Assert.Superset(new HashSet<string> { RuleIds.Tuoi, RuleIds.ChamRuong }, seen);
    }

    [Fact]
    public void Saving_in_the_middle_of_the_work_changes_nothing()
    {
        Simulation sim = WithDien(raining: false);
        Plant(sim, "ngo", grown: 0, Fields(sim, wet: false)[..12]);
        Plant(sim, "ngo", Data.Cay["ngo"].SoDemChin, Fields(sim, wet: false)[12..]);
        sim.Wait(1000);
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        foreach (Simulation s in (Simulation[])[sim, loaded]) s.Wait(6000);
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(loaded.Snapshot()));
        StateCheck.Run(Data, sim.State);
    }

    private static int StepAt(int hour) => (hour - 6) * 60 * Data.CanBang.BuocMoiPhutGame;

    private static TrangThaiDanLang DienIn(Simulation sim) => sim.State.DanLang.Single(v => v.Loai == Dien);

    private static Simulation Stocked()
    {
        Simulation sim = Simulation.NewGame(Data);
        Refill(sim);
        return sim;
    }

    private static void Refill(Simulation sim)
    {
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        (stock["go"], stock["rom"], stock["da"]) = (150, 80, 60);
    }

    private static void Build(Simulation sim, string id)
    {
        Refill(sim);
        Assert.Contains(Data.BanDo["lang_cu"].KichThuoc.TilesFrom(Corner), t => sim.Execute(new PlaceBuilding(id, t)) == Result.OK);
    }

    private static void SleepDays(Simulation sim, int days)
    {
        for (int i = 0; i < days; i++) sim.Execute(new Sleep());
    }

    /// <summary>Bác đã ở làng, có một cái giếng, ruộng trống, kho còn chỗ, và đang là sáng một ngày nắng hoặc mưa.</summary>
    private static Simulation WithDien(bool raining)
    {
        Simulation sim = Stocked();
        foreach (string id in (string[])[House, House, Granary, "gieng"]) Build(sim, id);
        while (!sim.State.DanLang.Any(v => v.Loai == Dien)) sim.Execute(new Sleep());
        do sim.Execute(new Sleep()); while (sim.IsRaining != raining);
        sim.State.RuongList.Clear();
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        foreach (string item in stock.Keys.ToArray()) stock[item] = 0;
        return sim;
    }

    private static Tile[] Fields(Simulation sim, bool wet) =>
        [.. Data.BanDo["lang_cu"].KichThuoc.TilesFrom(Corner).Where(t => sim.Map.GroundAt(t) is { Gieo: true } soil && soil.Ngap == wet)];

    private static void Plant(Simulation sim, string crop, int grown, IEnumerable<Tile> tiles) =>
        sim.State.RuongList.AddRange(tiles.Select(t => new TrangThaiRuong(t, crop, grown, daTuoi: false)));
}
