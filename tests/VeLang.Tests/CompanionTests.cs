using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Người chơi máy của bản cùng chơi thử: luôn có mặt, chơi đúng luật, nhường phần cho người chơi, không làm lệch ván một mình.</summary>
public class CompanionTests
{
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang"];

    private static GameData Real { get; } = GameData.Load(RealData.Files());

    [Fact]
    public void Twenty_companions_are_there_in_a_new_game_every_morning_and_after_loading()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        for (int day = 1; day <= 3; day++)
        {
            Assert.Equal(20, sim.State.BanChoi!.Count);
            Assert.All(sim.State.BanChoi, b => Assert.Equal(sim.Region.VungId, b.Than.VungId));
            // Cả đám đứng quanh cửa nhà, mỗi người một chỗ.
            Assert.All(sim.State.BanChoi, b => Assert.True(Math.Abs(b.Than.X - sim.State.NguoiChoi.X) + Math.Abs(b.Than.Y - sim.State.NguoiChoi.Y) <= 12));
            Assert.Equal(20, sim.State.BanChoi.DistinctBy(b => (b.Than.X, b.Than.Y)).Count());
            sim.Wait(5000);
            sim = new Simulation(Real, Reload(Real, sim), withCompanions: true);
            Assert.Equal(20, sim.State.BanChoi!.Count);
            sim.Execute(new Sleep());
        }
    }

    [Fact]
    public void They_join_a_village_that_was_played_alone()
    {
        Simulation alone = Simulation.NewGame(Real);
        alone.Wait(1000);
        Assert.Null(alone.State.BanChoi);
        Assert.Equal(20, new Simulation(Real, Reload(Real, alone), withCompanions: true).State.BanChoi!.Count);
        Assert.Null(new Simulation(Real, Reload(Real, alone)).State.BanChoi);
    }

    [Fact]
    public void Playing_alone_leaves_no_trace_of_them_in_the_save() =>
        Assert.DoesNotContain("ban_choi", GameStateJson.ToJson(Simulation.NewGame(Real).Snapshot()));

    [Fact]
    public void Everyone_does_something_and_nobody_gets_stuck()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        Dictionary<string, HashSet<Tile>> visited = sim.State.BanChoi!.ToDictionary(b => b.Id, _ => new HashSet<Tile>());
        HashSet<string> done = [];
        for (int step = 0; step < 20000; step++)
        {
            sim.Step(default);
            foreach (TrangThaiBanChoi b in sim.State.BanChoi!) visited[b.Id].Add(new Tile((int)b.Than.X, (int)b.Than.Y));
            foreach (IGameEvent e in sim.DrainEvents())
            {
                Assert.IsNotType<CompanionStuck>(e);
                if (e is CompanionDid { What: ActionDone work }) done.Add(work.ActionId);
            }
        }
        Assert.All(visited, v => Assert.True(v.Value.Count > 20, $"{v.Key} đứng yên gần như cả buổi."));
        Assert.Superset(new HashSet<string> { "chat_cay", "cat_co", "dao_dat", RuleIds.Nhat, RuleIds.CatKho }, done);
    }

    [Fact]
    public void The_player_always_has_a_share_left()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        for (int day = 1; day <= 4; day++)
        {
            sim.Wait(20000);
            foreach (TrangThaiVung region in sim.State.Vung)
            {
                BanDo map = Real.BanDo[region.BanDo];
                foreach (TaiNguyen resource in Real.TaiNguyen.Values)
                {
                    int all = map.Nen.Sum(row => row.Count(c => c == resource.KyHieu));
                    int taken = region.DaLay.Count(t => map.Nen[t.O.Y][t.O.X] == resource.KyHieu);
                    // Mấy người cùng tới một lúc nên lố được vài cái, không hơn.
                    Assert.True(taken <= all / 2 + 4, $"{resource.Id} ở {region.VungId}: đã lấy {taken} trên {all}.");
                }
            }
            Assert.All(Real.Mon.Keys, item => Assert.True(sim.InStock(item) <= Real.BanChoi.GiuToiDa + 30, $"Kho có {sim.InStock(item)} {item}."));
            sim.Execute(new Sleep());
        }
        Assert.Equal(24, sim.State.NguoiChoi.Tui.Single(s => s.Mon == "hat_ngo").So);
    }

    [Fact]
    public void Reloading_at_any_moment_changes_nothing_and_no_goods_are_lost()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation played = Simulation.NewGame(data, withCompanions: true), reloaded = Simulation.NewGame(data, withCompanions: true);
        Dictionary<string, int> expected = data.Mon.Keys.ToDictionary(item => item, played.State.Total);
        HashSet<string> done = [];
        foreach (Simulation sim in (Simulation[])[played, reloaded])
            foreach (Tile t in new TileSize(6, 4).TilesFrom(new Tile(13, 14))) sim.State.RuongList.Add(new TrangThaiRuong(t, "ngo", lon: t.Y < 17 ? 2 : 0, daTuoi: false));
        for (int day = 1; day <= 5; day++)
        {
            for (int step = 0; step < 9000; step++)
            {
                played.Step(default);
                reloaded.Step(default);
                reloaded.DrainEvents();
                foreach (CompanionDid did in played.DrainEvents().OfType<CompanionDid>())
                {
                    if (did.What is not ActionDone work) continue;
                    IReadOnlyDictionary<string, int>? made = work.ActionId == RuleIds.Gat ? data.Cay["ngo"].Ra : data.TaiNguyen.Values.FirstOrDefault(r => r.Viec == work.ActionId)?.Ra;
                    foreach ((string item, int amount) in made ?? new Dictionary<string, int>()) expected[item] += amount;
                    done.Add(work.ActionId);
                }
                Assert.All(expected, e => Assert.Equal(e.Value, played.State.Total(e.Key)));
                if (step % 701 == 0) reloaded = new Simulation(data, Reload(data, reloaded), withCompanions: true);
            }
            Assert.Equal(GameStateJson.ToJson(played.Snapshot()), GameStateJson.ToJson(reloaded.Snapshot()));
            played.Execute(new Sleep());
            reloaded.Execute(new Sleep());
        }
        Assert.Superset(new HashSet<string> { RuleIds.Tuoi, RuleIds.Gat, "chat_cay", "cat_co" }, done);
    }

    [Fact]
    public void They_step_aside_for_a_new_building_and_never_block_it()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        sim.State.CongTrinhList.First(c => c.Ton != null).TonKho!["go"] = 60;
        sim.State.CongTrinhList.First(c => c.Ton != null).TonKho!["rom"] = 40;
        foreach (TrangThaiBanChoi b in sim.State.BanChoiList) (b.Than.X, b.Than.Y) = (4.9, 14.5);

        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(3, 13))));

        Assert.All(sim.State.BanChoiList, b => Assert.True(sim.Map.IsWalkable(new Tile((int)b.Than.X, (int)b.Than.Y))));
        sim.Wait(3000);
        Assert.DoesNotContain(sim.DrainEvents(), e => e is CompanionStuck);
    }

    [Fact]
    public void A_place_with_no_way_to_it_is_reported()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        TrangThaiBanChoi an = sim.State.BanChoiList[0];
        (an.Cho, an.YDinh) = (0, new YDinh("chat_cay", an.Than.VungId, new Tile(39, 0), Buoc: 0));   // giữa sông
        sim.Step(default);
        CompanionStuck stuck = Assert.Single(sim.DrainEvents().OfType<CompanionStuck>());
        Assert.Equal((an.Id, CompanionProblem.KHONG_CO_DUONG, new Tile(39, 0)), (stuck.CompanionId, stuck.Problem, stuck.Goal));
    }

    /// <summary>Có đông người giúp thì làng lớn nhanh hơn, nhưng không được mất hết việc của người chơi. Số đo ghi ở <c>docs/PROGRESS.md</c>.</summary>
    [Fact]
    public void Two_weeks_together_still_leave_something_to_play_for()
    {
        AutoPlayer player = new(Real, PlaythroughTests.Newcomer, BuildOrder, withCompanions: true);
        List<PlayedDay> days = player.Play(14);
        string report = PlaythroughTests.Report(days);
        StateCheck.Run(Real, player.Sim.State);
        Assert.True(player.Problems.Count == 0, string.Join("\n", player.Problems));
        Assert.True(days.Find(d => d.News.Contains("chu_kha về"))?.Day is 3 or 4, report);
        Assert.True(days.Find(d => d.News.Contains("làng cấp 2"))?.Day >= 5, report);
        Assert.True(days.Find(d => d.News.Contains("xong cong_lang"))?.Day >= 10, report);
        Assert.Contains(RuleIds.Tuoi, player.Did.Keys);
    }

    private static GameState Reload(GameData data, Simulation sim)
    {
        GameState state = GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()));
        StateCheck.Run(data, state);
        return state;
    }
}
