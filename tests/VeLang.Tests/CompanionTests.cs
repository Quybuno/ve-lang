using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Người chơi máy: luôn có mặt, chơi đúng luật, lo đất của mình, quen dần với người chơi và nhờ thì mới sang giúp.</summary>
public class CompanionTests
{
    private static readonly string[] BuildOrder = ["nha_tranh", "san_phoi", "chuong_ga", "gieng", "nha_tranh", "kho_thoc", "kho_chung", "cong_lang"];

    private static GameData Real { get; } = GameData.Load(RealData.TogetherFiles());

    [Fact]
    public void The_neighbours_are_there_in_a_new_game_every_morning_and_after_loading()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        for (int day = 1; day <= 3; day++)
        {
            Assert.Equal(8, sim.State.BanChoi!.Count);
            Assert.All(sim.State.BanChoi, b => Assert.Equal(sim.Region.VungId, b.Than.VungId));
            // Ngày đầu cả xóm đứng quanh nhà người chơi, sau đó ai có đất thì ở đất hoặc nhà mình.
            Assert.All(sim.State.BanChoi, b =>
            {
                Tile door = sim.State.CongTrinhList.Find(c => c.Id == b.Nha && Real.CongTrinh[c.Loai].IsFinished(c.DemDaQua)) is { } house ? Real.CongTrinh[house.Loai].DoorAt(house.O)
                    : sim.State.Ngay > 1 && Real.BanChoi.PlotOf(b.Id) is { } plot ? plot.Kho : new Tile((int)sim.State.NguoiChoi.X, (int)sim.State.NguoiChoi.Y);
                Assert.True(Math.Abs(b.Than.X - door.X) + Math.Abs(b.Than.Y - door.Y) <= 12, b.Id);
            });
            Assert.Equal(8, sim.State.BanChoi.DistinctBy(b => (b.Than.X, b.Than.Y)).Count());
            sim.Wait(5000);
            sim = new Simulation(Real, Reload(Real, sim), withCompanions: true);
            Assert.Equal(8, sim.State.BanChoi!.Count);
            sim.Execute(new Sleep());
        }
    }

    [Fact]
    public void They_join_a_village_that_was_played_alone()
    {
        Simulation alone = Simulation.NewGame(Real);
        alone.Wait(1000);
        Assert.Null(alone.State.BanChoi);
        Assert.Equal(8, new Simulation(Real, Reload(Real, alone), withCompanions: true).State.BanChoi!.Count);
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
        Assert.Superset(new HashSet<string> { "chat_cay", "cat_co", RuleIds.Gieo, RuleIds.Tuoi, RuleIds.Nhat }, done);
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
            // Một người được nhờ kiếm gỗ, một người chăm ruộng làng cả ngày, người còn lại lo đất mình.
            foreach (TrangThaiBanChoi b in ((Simulation[])[played, reloaded]).SelectMany(sim => sim.State.BanChoiList).Where(b => b.Id is "an" or "binh"))
                (b.Nho, b.GiupDen) = (b.Id == "an" ? "go" : "ruong", int.MaxValue);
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

    /// <summary>Không nhờ thì cả tuần họ chỉ lo đất mình: kho làng không thêm món nào, làng không tự mọc thêm công trình nào.</summary>
    [Fact]
    public void Nobody_touches_the_village_unless_asked()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        Dictionary<string, int> before = Real.Mon.Keys.ToDictionary(item => item, sim.InStock);
        List<CompanionBuilt> built = [];
        int requests = 0;
        for (int day = 1; day <= 7; day++)
        {
            sim.Wait(12000);
            foreach (IGameEvent e in sim.DrainEvents())
            {
                if (e is CompanionBuilt b) built.Add(b);
                if (e is CompanionStored s) Assert.False(s.ForVillage, s.CompanionId);
                if (e is CompanionTraded t) Assert.False(t.ForVillage, t.CompanionId);
            }
            sim.Execute(new Sleep());
            int asked = sim.DrainEvents().OfType<CompanionRequested>().Count();
            Assert.True(asked <= 1);
            requests += asked;
        }
        StateCheck.Run(Real, sim.State);
        Assert.All(before, b => Assert.Equal(b.Value, sim.InStock(b.Key)));
        Assert.Equal(Simulation.NewGame(Real).State.CongTrinh.Count, sim.State.CongTrinh.Count(c => c.Chu == null));
        Assert.True(built.Where(b => Real.CongTrinh[b.DefId].Nguoi != null).DistinctBy(b => b.CompanionId).Count() >= 6, $"Mới có {built.Count} công trình đặt móng.");
        Assert.True(requests > 0, "Cả tuần phải có lúc họ xin một món.");
        Assert.All(sim.State.CongTrinh.Where(c => c.Chu != null), c =>
            Assert.All(Real.CongTrinh[c.Loai].FootprintAt(c.O), t => Assert.True(Real.BanChoi.PlotOf(c.Chu!)!.Khu.Contains(t))));
    }

    /// <summary>Mỗi lý do từ chối một trường hợp, theo đúng thứ tự xét.</summary>
    [Fact]
    public void Asking_for_help_can_be_refused_and_says_why()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        TrangThaiBanChoi an = Meet(sim, "an");
        Assert.Equal(Result.CHUA_CO_NHA, sim.Check(new AskHelpers("an", "go")));

        Settle(sim, "an", "khoa", "thao", "son");
        an = Meet(sim, "an");
        an.QuanHe = null;
        Assert.Equal(Result.CHUA_QUEN, sim.Check(new AskHelpers("an", "go")));
        Assert.Equal(Result.OK, sim.Execute(new GreetCompanion("an")));
        Assert.Equal(Result.OK, sim.Check(new AskHelpers("an", "go")));

        Meet(sim, "thao").QuanHe = new QuanHe(Diem: 1, NgayNoi: 1);
        Assert.Equal(Result.CHUA_RANH, sim.Check(new AskHelpers("thao", "go")));
        Meet(sim, "son").QuanHe = new QuanHe(Diem: 1, NgayNoi: 1);
        Assert.Equal(Result.KHONG_THICH, sim.Check(new AskHelpers("son", "ruong")));
        Meet(sim, "son").QuanHe = new QuanHe(Diem: 30, NgayNoi: 1);
        Assert.Equal(Result.OK, sim.Check(new AskHelpers("son", "ruong")));
        Meet(sim, "khoa").QuanHe = new QuanHe(Diem: 1, NgayNoi: 1, NoCong: 1);
        Assert.Equal(Result.NO_CONG, sim.Check(new AskHelpers("khoa", "go")));

        Meet(sim, "an");
        Assert.Equal(Result.OK, sim.Execute(new AskHelpers("an", "go")));
        Meet(sim, "an");
        Assert.Equal(Result.DA_GIUP, sim.Check(new AskHelpers("an", "go")));
    }

    /// <summary>Nhận lời thì gom gỗ về kho làng ba giờ rồi về nhà; lưu rồi nạp giữa chừng vẫn giống hệt.</summary>
    [Fact]
    public void A_neighbour_who_agrees_works_for_three_hours_then_goes_home()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        Settle(sim, "an");
        TrangThaiBanChoi an = Meet(sim, "an");
        sim.Execute(new GreetCompanion("an"));
        int wood = sim.InStock("go");
        Assert.Equal(Result.OK, sim.Execute(new AskHelpers("an", "go")));
        Simulation reloaded = new(Real, Reload(Real, sim), withCompanions: true);
        sim.DrainEvents();
        for (int step = 0; step < 4 * 60 * Real.CanBang.BuocMoiPhutGame; step++)
        {
            sim.Step(default);
            reloaded.Step(default);
        }
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(reloaded.Snapshot()));
        an = sim.State.BanChoiList.Find(b => b.Id == "an")!;
        Assert.Null(an.Nho);
        Assert.Null(an.DangGiup);
        Assert.True(sim.InStock("go") > wood, "Ba giờ mà kho làng không thêm gỗ.");
        Assert.All(sim.DrainEvents().OfType<CompanionStored>().Where(s => s.ForVillage), s => Assert.Equal("an", s.CompanionId));
    }

    /// <summary>Đây là chỗ người chơi thấy rõ nhất được giúp: nhờ đóng nhà thì nhà lên ngay trong ngày.</summary>
    [Fact]
    public void An_asked_neighbour_raises_the_players_house_the_same_day()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        Settle(sim, "an");
        TrangThaiCongTrinh storage = sim.State.CongTrinhList.First(c => c.Ton != null);
        (storage.TonKho!["go"], storage.TonKho["rom"]) = (60, 40);
        Tile spot = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => Real.BanChoi.DatLang.Contains(t) && sim.Check(new PlaceBuilding("nha_tranh", t)) == Result.OK);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("nha_tranh", spot)));
        Meet(sim, "an");
        sim.Execute(new GreetCompanion("an"));
        Assert.Equal(Result.OK, sim.Execute(new AskHelpers("an", "dung")));
        sim.DrainEvents();
        int day = sim.State.Ngay;
        sim.Wait(9000);
        Assert.Single(sim.DrainEvents().OfType<CompanionFinished>(), f => f.Owner == null && f.CompanionId == "an");
        Assert.Equal(day, sim.State.Ngay);
    }

    /// <summary>Quen dần nhờ chuyện trò, tưới hộ, tặng quà và giúp đúng món; họ nhớ và nhắc lại.</summary>
    [Fact]
    public void They_get_to_know_you_and_remember()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        TrangThaiBanChoi an = Meet(sim, "an");
        Assert.Equal(0, sim.Familiarity("an"));
        sim.Execute(new GreetCompanion("an"));
        sim.Execute(new GreetCompanion("an"));
        Assert.Equal((1, 1), (sim.Familiarity("an"), an.QuanHe!.Diem));

        sim.State.NguoiChoi.Tay = new SoHang("ngo", 3);
        int kept = an.Kho?.GetValueOrDefault("ngo") ?? 0;
        Assert.Equal(Result.OK, sim.Execute(new GiftCompanion("an")));
        Assert.Equal((2, kept + 1, 5), (sim.State.NguoiChoi.Tay!.So, an.Kho!["ngo"], an.QuanHe.Diem));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new GiftCompanion("an")));

        an.Xin = new SoHang("go", 5);
        sim.State.CongTrinhList.First(c => c.Ton != null).TonKho!["go"] = 8;
        Assert.Equal(Result.OK, sim.Execute(new GiveToCompanion("an")));
        Assert.Equal((3, -1, 10), (sim.InStock("go"), an.QuanHe.NoCong, an.QuanHe.Diem));
        Assert.Null(an.Xin);
        Assert.Equal(2, sim.Familiarity("an"));

        sim.DrainEvents();
        sim.Execute(new GreetCompanion("an"));
        CompanionGreeted greeted = Assert.Single(sim.DrainEvents().OfType<CompanionGreeted>());
        Assert.Equal((Memory.Given, "go"), (greeted.Told!.Loai, greeted.Told.Mon));

        // Tưới hộ một ô trên đất họ.
        Tile young = Real.BanChoi.PlotOf("binh")!.Ruong.O;
        sim.State.RuongList.Add(new TrangThaiRuong(young, "ngo", lon: 0, daTuoi: false));
        sim.State.NguoiChoi.Tay = null;
        sim.PutPlayer(young.X, young.Y + 1, Huong.Len);
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        sim.Wait(300);
        TrangThaiBanChoi binh = sim.State.BanChoiList.Find(b => b.Id == "binh")!;
        Assert.Contains(binh.QuanHe!.KyNiem!, m => m.Loai == Memory.Water);
        Assert.Equal(0, sim.Familiarity("binh"));
    }

    private static TrangThaiBanChoi Meet(Simulation sim, string id)
    {
        TrangThaiBanChoi b = sim.State.BanChoiList.Find(x => x.Id == id)!;
        sim.PutPlayer(b.Than.LangId, b.Than.VungId, new Tile((int)b.Than.X, (int)b.Than.Y));
        return b;
    }

    /// <summary>Chờ tới khi những người này đều có nhà, rồi dừng ở đầu một buổi sáng.</summary>
    private static void Settle(Simulation sim, params string[] ids)
    {
        bool Housed(string id) => sim.State.BanChoiList.Find(b => b.Id == id) is { Nha: { } house }
            && sim.State.Vung.SelectMany(v => v.CongTrinh).Any(c => c.Id == house && Real.CongTrinh[c.Loai].IsFinished(c.DemDaQua));
        for (int day = 0; day < 6 && !ids.All(Housed); day++)
        {
            sim.Wait(15000);
            sim.Execute(new Sleep());
        }
        Assert.All(ids, id => Assert.True(Housed(id), id));
        sim.DrainEvents();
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

    /// <summary>Bản đồ rộng sinh ra từ bản đồ chơi một mình, nên sửa làng ở bản kia mà quên chạy <c>tools/ban_do/rong.js</c> thì biết ngay.</summary>
    [Fact]
    public void The_wide_map_holds_the_whole_village_unchanged()
    {
        BanDo solo = GameData.Load(RealData.Files()).BanDo["lang_cu"], wide = Real.BanDo["lang_cu"];
        // Khác một điều: trong game thật người chơi tự dựng nhà, nên không có nhà sẵn và bếp lửa nằm ở gốc đa.
        CongTrinhCoSan Store(BanDo map) => map.CongTrinh.Single(c => c.Loai == "kho_nho");
        Tile shift = new(Store(wide).O.X - Store(solo).O.X, Store(wide).O.Y - Store(solo).O.Y);
        Assert.True(wide.Nen[0].Length * wide.Nen.Count >= 3 * solo.Nen[0].Length * solo.Nen.Count);
        Assert.DoesNotContain(wide.CongTrinh, c => Real.CongTrinh[c.Loai].ChoNgu);
        Assert.Equal(solo.CongTrinh.Where(c => c.Loai is not ("nha_nguoi_choi" or "bep_lua")).Select(c => (c.Loai, c.O.X + shift.X, c.O.Y + shift.Y)),
            wide.CongTrinh.Where(c => c.Loai != "bep_lua").Select(c => (c.Loai, c.O.X, c.O.Y)));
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
        Assert.True(days.Find(d => d.News.Contains("làng cấp 2"))?.Day is >= 4 and <= 8, report);
        // Cổng làng là đích xa: máy chơi thử không nhờ ai thì mãi ngoài ngày 11, nên tuần đầu còn cái để làm.
        Assert.DoesNotContain(days.Take(5), d => d.News.Contains("xong cong_lang"));
        Assert.All(days, d => Assert.NotEmpty(d.News));
        Assert.Contains(RuleIds.Tuoi, player.Did.Keys);
    }

    [Fact]
    public void Sitting_under_the_banyan_on_the_first_day_you_meet_at_least_three_neighbours()
    {
        Simulation sim = Simulation.NewGame(Real, withCompanions: true);
        sim.PutPlayer(sim.State.NguoiChoi.LangId, sim.State.NguoiChoi.VungId, Real.BanDo["lang_cu"].DiemNghi);
        HashSet<string> met = [];
        for (int step = 0; step < 54000; step++)
        {
            sim.Step(default);
            if (step % 60 == 0 && sim.CompanionHere() is { } id) met.Add(id);
        }
        Assert.True(met.Count >= 3, $"Chỉ gặp: {string.Join(", ", met)}");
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
                time = (time.Idle + sim.State.BanChoi!.Count(b => b.YDinh == null), time.All + 8);
                done.UnionWith(sim.DrainEvents().OfType<CompanionDid>().Select(d => d.What).OfType<ActionDone>().Select(d => d.ActionId));
            }
            sim.Execute(new Sleep());
            Assert.DoesNotContain(sim.DrainEvents(), e => e is CompanionStuck);
            buildings.Add(sim.State.CongTrinh.Count(c => c.Chu != null));
        }

        StateCheck.Run(Real, sim.State);
        Assert.All(sim.State.BanChoi!, b => Assert.NotNull(b.Nha));
        Assert.Superset(new HashSet<string> { RuleIds.Gieo, RuleIds.Tuoi, RuleIds.Gat, "chat_cay", "cat_co" }, done);
        Assert.True(time.Idle < time.All * 0.4, $"Đứng không {time.Idle} trên {time.All}.");
        Assert.True(buildings[0] < buildings[1] && buildings[^1] >= 25, string.Join(" ", buildings));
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
