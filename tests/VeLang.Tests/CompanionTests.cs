using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Người chơi máy của bản cùng chơi thử: luôn có mặt, chơi đúng luật, nhường phần cho người chơi, không làm lệch ván một mình.</summary>
public class CompanionTests
{
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang"];

    private static GameData Real { get; } = GameData.Load(RealData.TogetherFiles());

    [Fact]
    public void Twenty_companions_are_there_in_a_new_game_every_morning_and_after_loading()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        for (int day = 1; day <= 3; day++)
        {
            Assert.Equal(20, sim.State.BanChoi!.Count);
            Assert.All(sim.State.BanChoi, b => Assert.Equal(sim.Region.VungId, b.Than.VungId));
            // Đứng quanh cửa nhà người chơi, nhóm nào có nhà xong rồi thì quanh cửa nhà mình, mỗi người một chỗ.
            Assert.All(sim.State.BanChoi, b =>
            {
                Tile door = sim.State.CongTrinhList.Find(c => c.Id == b.Nha && Real.CongTrinh[c.Loai].IsFinished(c.DemDaQua)) is { } house
                    ? Real.CongTrinh[house.Loai].DoorAt(house.O) : new Tile((int)sim.State.NguoiChoi.X, (int)sim.State.NguoiChoi.Y);
                Assert.True(Math.Abs(b.Than.X - door.X) + Math.Abs(b.Than.Y - door.Y) <= 12, b.Id);
            });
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
                foreach (TaiNguyen resource in Real.TaiNguyen.Values.Where(r => r.MocLai?.Phan == null))
                {
                    int all = map.Nen.Sum(row => row.Count(c => c == resource.KyHieu));
                    int taken = region.DaLay.Count(t => map.Nen[t.O.Y][t.O.X] == resource.KyHieu);
                    // Mấy người cùng tới một lúc nên lố được vài cái, không hơn.
                    Assert.True(taken <= all * (1 - Real.BanChoi.ChuaLai) + 5, $"{resource.Id} ở {region.VungId}: đã lấy {taken} trên {all}.");
                }
                // Lớp cuối của nền hoang có món đồ cũ, để người chơi tự tìm thấy.
                Assert.All(region.NenHoang, n => Assert.True(n.Lop < Real.NenHoang[map.NenHoang.First(p => p.O == n.O).Loai].Lop.Count));
            }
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
                foreach (IGameEvent e in played.DrainEvents())
                {
                    if (e is CompanionBuilt built)
                        foreach ((string item, int amount) in data.CongTrinh[built.DefId].ChiPhi) expected[item] -= amount;
                    if (e is AnimalFed or CompanionDid { What: AnimalFed })
                        foreach ((string item, int amount) in data.VatNuoi["ga"].An) expected[item] -= amount;
                    if (e is not CompanionDid { What: ActionDone work }) continue;
                    if (work.ActionId == RuleIds.Gieo) expected["hat_ngo"]--;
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
            // Trứng đẻ trong đêm có kiểm thử riêng, ở đây chỉ xét ban ngày.
            expected = data.Mon.Keys.ToDictionary(item => item, played.State.Total);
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

    /// <summary>Đang ôm rơm ra nhặt nốt rơm mà có người lấy trước: ô đó còn ngô cũng không phải chỗ kẹt, họ chỉ nghĩ việc khác.</summary>
    [Fact]
    public void Losing_a_pile_to_someone_else_is_not_being_stuck()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        TrangThaiBanChoi an = sim.State.BanChoiList[0];
        Tile here = new((int)an.Than.X, (int)an.Than.Y), pile = new(here.X, here.Y - 1);
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, pile, "ngo", 6));
        an.Than.Tay = new SoHang("rom", 5);
        (an.Cho, an.YDinh) = (0, new YDinh(RuleIds.Nhat, an.Than.VungId, pile, Buoc: 0));
        sim.Step(default);
        Assert.Null(an.Than.DangLam);
        Assert.DoesNotContain(sim.DrainEvents(), e => e is CompanionStuck);
    }

    /// <summary>Cây mọc lại đúng chỗ họ định ra ngồi chơi là chuyện thường, họ đổi ý chứ không đứng chờ.</summary>
    [Fact]
    public void They_change_their_mind_when_a_tree_grows_where_they_meant_to_sit()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        TrangThaiBanChoi an = sim.State.BanChoiList[0];
        Tile tree = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => sim.Map.ResourceAt(t) is { Di: false });
        (an.Cho, an.YDinh) = (0, new YDinh(RuleIds.NgoiChoi, an.Than.VungId, tree, Buoc: 0));
        sim.Step(default);
        Assert.Null(an.YDinh);
        Assert.DoesNotContain(sim.DrainEvents(), e => e is CompanionStuck);
    }

    /// <summary>Kho đầy gỗ và rơm thì đá không vào được. Hai công trình đứng đầu cần đá phải nhường cho căn nhà đủ hàng rồi.</summary>
    [Fact]
    public void A_full_storage_does_not_stop_the_village()
    {
        Dictionary<string, string> files = RealData.TogetherFiles();
        const string companions = "data/ban_choi.json", first = "\"du_dinh\": [";
        Assert.Contains(first, files[companions]);
        files[companions] = files[companions].Replace(first, first + "\"gieng\", \"gieng\", ");
        GameData data = GameData.Load(files);
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        TrangThaiCongTrinh storage = sim.State.CongTrinhList.First(c => c.Ton != null);
        storage.TonKho!["go"] = 200;
        storage.TonKho!["rom"] = data.CongTrinh[storage.Loai].Kho!.SucChua - storage.TonKho.Where(t => t.Key != "rom").Sum(t => t.Value);
        sim.Wait(6000);
        Assert.Contains(sim.DrainEvents(), e => e is CompanionBuilt { DefId: "nha_tranh" });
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
        Assert.True(days.Find(d => d.News.Contains("chu_kha về"))?.Day is 2 or 3, report);
        Assert.True(days.Find(d => d.News.Contains("làng cấp 2"))?.Day >= 4, report);
        Assert.True(days.Find(d => d.News.Contains("xong cong_lang"))?.Day >= 8, report);
        Assert.Contains(RuleIds.Tuoi, player.Did.Keys);
    }

    /// <summary>Họ sống trong làng thật: mỗi nhóm có nhà và ruộng riêng, làng có thêm nhà cho dân, và chẳng mấy khi đứng không.</summary>
    [Fact]
    public void Left_alone_they_farm_and_build_all_day()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        HashSet<string> done = [];
        (int Idle, int All) time = (0, 0);
        for (int day = 1; day <= 8; day++)
        {
            for (int step = 0; step < Real.CanBang.BuocMoiNgay; step++)
            {
                sim.Step(default);
                if (step % 60 != 0) continue;
                time = (time.Idle + sim.State.BanChoi!.Count(b => b.YDinh == null), time.All + 20);
                done.UnionWith(sim.DrainEvents().OfType<CompanionDid>().Select(d => d.What).OfType<ActionDone>().Select(d => d.ActionId));
            }
            sim.Execute(new Sleep());
            Assert.DoesNotContain(sim.DrainEvents(), e => e is CompanionStuck);
        }

        StateCheck.Run(Real, sim.State);
        Assert.Superset(new HashSet<string> { RuleIds.Gieo, RuleIds.Tuoi, RuleIds.Gat, RuleIds.DonNen, RuleIds.CatKho, "chat_cay", "cat_co", "dao_dat" }, done);
        Assert.True(time.Idle < time.All * 0.15, $"Đứng không {time.Idle} trên {time.All}.");
        TrangThaiCongTrinh[] houses = [.. sim.State.Vung.SelectMany(v => v.CongTrinh)];
        foreach (IGrouping<int, NguoiBanChoi> group in Real.BanChoi.Nguoi.GroupBy(n => n.Nhom))
        {
            int house = Assert.Single(sim.State.BanChoi!.Where(b => group.Any(n => n.Id == b.Id)).Select(b => b.Nha).Distinct())!.Value;
            Assert.Equal(Real.BanChoi.Nhom[group.Key - 1].DatNha, houses.Single(c => c.Id == house).O);
        }
        // Dân làng dọn về nhà của làng, không ở nhờ nhà của người chơi máy.
        TrangThaiDanLang[] villagers = [.. sim.State.Vung.SelectMany(v => v.DanLang)];
        Assert.Contains(villagers, v => v.Loai == "chu_kha");
        Assert.DoesNotContain(villagers, v => sim.State.BanChoi!.Any(b => b.Nha == v.Nha));
    }

    private static GameState Reload(GameData data, Simulation sim)
    {
        GameState state = GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()));
        StateCheck.Run(data, state);
        return state;
    }
}
