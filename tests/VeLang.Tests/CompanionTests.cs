using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Người chơi máy của bản cùng chơi thử: luôn có mặt, chơi đúng luật, không làm lệch ván một mình. Năm người ở lại giúp làng, mười lăm người dựng cơ ngơi trên đất của mình.</summary>
public class CompanionTests
{
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang"];

    private static GameData Real { get; } = GameData.Load(RealData.TogetherFiles());
    private static HashSet<string> Helpers { get; } = [.. Real.BanChoi.Nguoi.Where(n => n.Dat == null).Select(n => n.Id)];

    [Fact]
    public void Twenty_companions_are_there_in_a_new_game_every_morning_and_after_loading()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        for (int day = 1; day <= 3; day++)
        {
            Assert.Equal(20, sim.State.BanChoi!.Count);
            Assert.All(sim.State.BanChoi, b => Assert.Equal(sim.Region.VungId, b.Than.VungId));
            // Ngày đầu cả xóm đứng quanh nhà người chơi, sau đó ai có đất thì ở đất hoặc nhà mình.
            Assert.All(sim.State.BanChoi, b =>
            {
                Tile door = sim.State.CongTrinhList.Find(c => c.Id == b.Nha && Real.CongTrinh[c.Loai].IsFinished(c.DemDaQua)) is { } house ? Real.CongTrinh[house.Loai].DoorAt(house.O)
                    : sim.State.Ngay > 1 && Real.BanChoi.PlotOf(b.Id) is { } plot ? plot.Kho : new Tile((int)sim.State.NguoiChoi.X, (int)sim.State.NguoiChoi.Y);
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
        Assert.Superset(new HashSet<string> { "chat_cay", "cat_co", RuleIds.Gieo, RuleIds.Tuoi, RuleIds.Nhat, RuleIds.CatKho }, done);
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
                // Chỉ phải chừa ở đất làng, rừng ngoài rìa thì ai lấy cũng được.
                bool IsVillageLand(Tile t) => region.VungId != sim.Region.VungId || Real.BanChoi.DatLang.Contains(t);
                foreach (TaiNguyen resource in Real.TaiNguyen.Values.Where(r => r.MocLai?.Phan == null))
                {
                    int all = new TileSize(map.Nen[0].Length, map.Nen.Count).TilesFrom(new Tile(0, 0)).Count(t => map.Nen[t.Y][t.X] == resource.KyHieu && IsVillageLand(t));
                    int taken = region.DaLay.Count(t => map.Nen[t.O.Y][t.O.X] == resource.KyHieu && IsVillageLand(t.O));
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
        int storedAtHome = 0;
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
                    if (e is CompanionStored { ForVillage: false }) storedAtHome++;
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
        Assert.True(storedAtHome > 0, "Người tự lập phải có lúc mang hàng về nhà.");
    }

    [Fact]
    public void They_step_aside_for_a_new_building_and_never_block_it()
    {
        GameData data = GameData.Load(TestWorld.Files());
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        sim.State.CongTrinhList.First(c => c.Ton != null).TonKho!["go"] = 60;
        sim.State.CongTrinhList.First(c => c.Ton != null).TonKho!["rom"] = 40;
        foreach (TrangThaiBanChoi b in sim.State.BanChoiList) (b.Than.X, b.Than.Y) = (27.9, 19.5);

        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", new Tile(26, 18))));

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

    /// <summary>Kho làng đầy thì năm người giúp làng hết chỗ cất, nhưng cả xóm vẫn dựng nhà bình thường.</summary>
    [Fact]
    public void A_full_storage_does_not_stop_the_neighbours()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        TrangThaiCongTrinh storage = sim.State.CongTrinhList.First(c => c.Ton != null);
        storage.TonKho!["go"] = Real.CongTrinh[storage.Loai].Kho!.SucChua - storage.TonKho.Where(t => t.Key != "go").Sum(t => t.Value);
        sim.Wait(20000);
        IGameEvent[] events = [.. sim.DrainEvents()];
        Assert.Contains(events, e => e is CompanionBuilt { DefId: "nha_tranh" });
        Assert.DoesNotContain(events, e => e is CompanionStuck);
    }

    /// <summary>Ngày đầu người chơi đứng yên: ai có đất cũng có nhà, còn làng của người chơi thì chỉ đầy thêm kho chứ không ai xây hộ.</summary>
    [Fact]
    public void Neighbours_build_on_their_own_land_and_leave_the_village_to_the_player()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        List<CompanionBuilt> built = [];
        HashSet<string> hammered = [];
        for (int step = 0; step < 40000; step++)
        {
            sim.Step(default);
            foreach (IGameEvent e in sim.DrainEvents())
            {
                if (e is CompanionBuilt b) built.Add(b);
                if (e is CompanionFinished f) hammered.UnionWith(f.Helpers);
                if (e is CompanionStored s) Assert.Equal(Helpers.Contains(s.CompanionId), s.ForVillage);
                if (e is CompanionTraded t) Assert.Equal(Helpers.Contains(t.CompanionId), t.ForVillage);
            }
        }
        StateCheck.Run(Real, sim.State);
        Assert.DoesNotContain(built, b => Helpers.Contains(b.CompanionId));
        Assert.True(built.Where(b => Real.CongTrinh[b.DefId].Nguoi != null).DistinctBy(b => b.CompanionId).Count() >= 12, $"Mới có {built.Count} công trình đặt móng.");
        Assert.True(hammered.Overlaps(Helpers), "Người giúp làng rảnh thì sang đóng nhà giúp hàng xóm.");
        Assert.True(sim.State.CongTrinh.Count(c => c.Chu != null && Real.CongTrinh[c.Loai] is { Nguoi: not null } def && def.IsFinished(c.DemDaQua)) >= 8);
        Assert.All(sim.State.CongTrinh.Where(c => c.Chu != null), c =>
            Assert.All(Real.CongTrinh[c.Loai].FootprintAt(c.O), t => Assert.True(Real.BanChoi.PlotOf(c.Chu!)!.Khu.Contains(t))));
        Assert.Equal(Simulation.NewGame(Real).State.CongTrinh.Count, sim.State.CongTrinh.Count(c => c.Chu == null));
        Assert.True(sim.InStock("go") >= 60 && sim.InStock("rom") >= 40, $"Nửa ngày thì năm người giúp phải gom đủ hàng cho căn nhà đầu tiên, mới có {sim.InStock("go")} gỗ, {sim.InStock("rom")} rơm.");
        Assert.All(sim.State.BanChoiList.Where(b => Helpers.Contains(b.Id)), b => Assert.Null(b.Nha));
    }

    /// <summary>Đây là chỗ người chơi thấy rõ nhất có người giúp: đặt móng xong thì nhà lên trong ngày, không phải chờ qua đêm.</summary>
    [Fact]
    public void Helpers_raise_the_players_house_the_same_day()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        TrangThaiCongTrinh storage = sim.State.CongTrinhList.First(c => c.Ton != null);
        (storage.TonKho!["go"], storage.TonKho["rom"]) = (60, 40);
        Tile spot = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => Real.BanChoi.DatLang.Contains(t) && sim.Check(new PlaceBuilding("nha_tranh", t)) == Result.OK);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", spot)));
        sim.DrainEvents();
        sim.Wait(12000);
        CompanionFinished finished = Assert.Single(sim.DrainEvents().OfType<CompanionFinished>(), f => f.Owner == null);
        Assert.Contains(finished.CompanionId, Helpers);
        Assert.Equal(1, sim.State.Ngay);
    }

    /// <summary>Đất hàng xóm thì không dựng lên, không gặt mất ngô, nhưng tưới giúp được.</summary>
    [Fact]
    public void The_player_may_water_a_neighbours_field_but_not_take_from_it()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        ManhDat plot = Real.BanChoi.Dat[0];
        Assert.Equal(Result.VUONG, sim.Check(new PlaceBuilding("nha_tranh", plot.Dung[0].O)));

        Tile ripe = plot.Ruong.O, young = ripe with { X = ripe.X + 1 };
        sim.State.RuongList.Add(new TrangThaiRuong(ripe, "ngo", lon: Real.Cay["ngo"].SoDemChin, daTuoi: false));
        sim.State.RuongList.Add(new TrangThaiRuong(young, "ngo", lon: 0, daTuoi: false));
        sim.PutPlayer(ripe.X, ripe.Y + 1, Huong.Len);
        Assert.Null(sim.PeekInteract());
        sim.PutPlayer(young.X, young.Y + 1, Huong.Len);
        Assert.Equal(RuleIds.Tuoi, sim.PeekInteract()?.ActionId);
    }

    /// <summary>Nhờ kiếm gỗ thì họ đi kiếm gỗ, thôi nhờ thì họ lại tự chọn. Chỉ nhờ được người giúp làng.</summary>
    [Fact]
    public void The_player_can_ask_the_helpers_for_a_kind_of_work()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        Assert.Equal(Result.OK, sim.Execute(new AskHelpers(null, "go")));
        Assert.All(sim.State.BanChoiList, b => Assert.Equal(Helpers.Contains(b.Id) ? "go" : null, b.Nho));
        sim.Wait(6000);
        string[] work = [.. sim.DrainEvents().OfType<CompanionDid>().Where(d => Helpers.Contains(d.CompanionId)).Select(d => d.What).OfType<ActionDone>().Select(d => d.ActionId)];
        Assert.True(work.Count(a => a == "chat_cay") >= 10, $"Chỉ chặt được {work.Count(a => a == "chat_cay")} cây.");
        Assert.DoesNotContain("cat_co", work);

        Assert.Equal(Result.OK, sim.Execute(new AskHelpers("an", null)));
        Assert.Null(sim.State.BanChoiList.Find(b => b.Id == "an")!.Nho);
        Assert.Equal(4, sim.State.BanChoiList.Count(b => b.Nho == "go"));
    }

    /// <summary>Bản đồ rộng sinh ra từ bản đồ chơi một mình, nên sửa làng ở bản kia mà quên chạy <c>tools/ban_do/rong.js</c> thì biết ngay.</summary>
    [Fact]
    public void The_wide_map_holds_the_whole_village_unchanged()
    {
        BanDo solo = GameData.Load(RealData.Files()).BanDo["lang_cu"], wide = Real.BanDo["lang_cu"];
        Tile shift = wide.CongTrinh[0].O with { X = wide.CongTrinh[0].O.X - solo.CongTrinh[0].O.X, Y = wide.CongTrinh[0].O.Y - solo.CongTrinh[0].O.Y };
        Assert.True(wide.Nen[0].Length * wide.Nen.Count >= 3 * solo.Nen[0].Length * solo.Nen.Count);
        Assert.Equal(solo.CongTrinh.Select(c => (c.Loai, c.O.X + shift.X, c.O.Y + shift.Y)), wide.CongTrinh.Select(c => (c.Loai, c.O.X, c.O.Y)));
        int different = new TileSize(solo.Nen[0].Length, solo.Nen.Count).TilesFrom(new Tile(0, 0)).Count(t => solo.Nen[t.Y][t.X] != wide.Nen[t.Y + shift.Y][t.X + shift.X]);
        Assert.True(different <= 60, $"{different} ô của làng khác bản chơi một mình.");
    }

    /// <summary>Có đông người giúp thì làng lớn nhanh hơn, nhưng không được mất hết việc của người chơi. Số đo ghi ở <c>docs/PROGRESS.md</c>.</summary>
    [Fact]
    public void A_week_together_still_leaves_something_to_play_for()
    {
        AutoPlayer player = new(Real, PlaythroughTests.Newcomer, BuildOrder, withCompanions: true);
        // Ngày 4, 7, 10 có thuyền. Lỡ mua gạch một chuyến thì chuyến sau vẫn kịp, nên chờ hết ngày 11.
        List<PlayedDay> days = player.Play(11);
        string report = PlaythroughTests.Report(days);
        StateCheck.Run(Real, player.Sim.State);
        Assert.True(player.Problems.Count == 0, string.Join("\n", player.Problems));
        Assert.True(days.Find(d => d.News.Contains("chu_kha về"))?.Day is 2 or 3, report);
        Assert.True(days.Find(d => d.News.Contains("làng cấp 2"))?.Day >= 4, report);
        Assert.True(days.Find(d => d.News.Contains("xong cong_lang"))?.Day >= 6, report);
        Assert.Contains(RuleIds.Tuoi, player.Did.Keys);
    }

    /// <summary>Để mặc họ mấy ngày: cơ ngơi lớn dần, nuôi được gà, gặt được ngô, và chẳng mấy khi đứng không.</summary>
    [Fact]
    public void Left_alone_they_farm_build_and_raise_hens()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        HashSet<string> done = [];
        List<int> buildings = [];
        (int Idle, int All) time = (0, 0);
        for (int day = 1; day <= 5; day++)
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
            buildings.Add(sim.State.CongTrinh.Count(c => c.Chu != null));
        }

        StateCheck.Run(Real, sim.State);
        Assert.All(sim.State.BanChoi!.Where(b => !Helpers.Contains(b.Id)), b => Assert.NotNull(b.Nha));
        Assert.Superset(new HashSet<string> { RuleIds.Gieo, RuleIds.Tuoi, RuleIds.Gat, RuleIds.DonNen, RuleIds.CatKho, "chat_cay", "cat_co" }, done);
        Assert.True(time.Idle < time.All * 0.4, $"Đứng không {time.Idle} trên {time.All}.");
        Assert.True(buildings[0] < buildings[1] && buildings[^1] >= 60, string.Join(" ", buildings));
        Assert.Contains(sim.State.VatNuoi, a => sim.State.CongTrinh.Any(c => c.Id == a.Chuong && c.Chu != null));
        // Dân làng không ở nhờ nhà của người chơi máy.
        Assert.DoesNotContain(sim.State.Vung.SelectMany(v => v.DanLang), v => sim.State.BanChoi!.Any(b => b.Nha == v.Nha));
    }

    private static GameState Reload(GameData data, Simulation sim)
    {
        GameState state = GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()));
        StateCheck.Run(data, state);
        return state;
    }
}
