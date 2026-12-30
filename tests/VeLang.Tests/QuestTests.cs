using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;
using static VeLang.Tests.LevelThreeTests;

namespace VeLang.Tests;

/// <summary>Đợt năm của MILESTONE_5_PLAN.md: sổ việc làng, chạy trên dữ liệu thật.</summary>
public class QuestTests
{
    private const string BaTo = "ba_to", Lamp = "den_con_co", LampStory = "ngon_den";
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly string[] FirstSteps = [.. Data.NhiemVu.Values.Where(q => q.Chuong == 0).Select(q => q.Id)];

    // ---- Việc đầu tiên ----

    [Fact]
    public void New_game_points_at_the_first_person_to_meet()
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.Equal(FirstSteps, sim.Quests!.First.Select(q => q.Def.Id));
        Assert.Equal(FirstSteps[0], sim.Quests.Next!.Def.Id);
        Assert.Empty(sim.Quests.Village);
        Assert.Empty(sim.Quests.Today);
        Assert.Equal(sim.State.DanLang.Single(v => v.Loai == BaTo).O, sim.GuideTile);
    }

    [Fact]
    public void Greeting_counts_once_a_day_and_gives_the_reward()
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GreetVillager()));
        MeetBaTo(sim);
        int seeds = sim.State.Total("hat_ngo");
        Assert.Equal(Result.OK, sim.Execute(new GreetVillager()));
        Assert.Equal(Result.OK, sim.Execute(new GreetVillager()));
        // Làng gốc có nhà sẵn, nên việc dựng lều xong ngay khi tới lượt.
        Assert.Equal([new QuestDone(FirstSteps[0]), new QuestDone("dung_leu")], sim.DrainEvents().OfType<QuestDone>());
        Assert.Equal(seeds + Data.NhiemVu[FirstSteps[0]].Thuong!["hat_ngo"], sim.State.Total("hat_ngo"));
        Assert.Equal(1, sim.State.SoViec!.Single().Dem.Single(c => c.Viec == RuleIds.NoiChuyen).So);
        Assert.Equal(FirstSteps[2], sim.Quests!.Next!.Def.Id);
        StateCheck.Run(Data, sim.State);
    }

    /// <summary>Người chơi làm trước, chưa ai nhắc, thì tới lượt là xong ngay.</summary>
    [Fact]
    public void Work_done_ahead_of_its_turn_still_counts()
    {
        Simulation sim = Simulation.NewGame(Data);
        Tile field = sim.GuideAfterGreeting();
        sim.PutPlayer(field.X, field.Y, Huong.Phai);
        Simulation early = Simulation.NewGame(Data);
        for (int i = 0; i < 6; i++) SowOne(early);
        Assert.Empty(early.DrainEvents().OfType<QuestDone>());
        MeetBaTo(early);
        early.Execute(new GreetVillager());
        Assert.Equal(FirstSteps.Take(3), early.DrainEvents().OfType<QuestDone>().Select(q => q.QuestId));
    }

    /// <summary>Đi lần lượt theo chỗ được chỉ thì xong hết các việc đầu tiên, không lúc nào mất dấu.</summary>
    [Fact]
    public void Following_the_marker_leads_to_the_first_household()
    {
        (List<PlayedDay> days, AutoPlayer player) = Played(5);
        Assert.Equal(FirstSteps, player.Quests.Select(q => q.Quest).Intersect(FirstSteps));
        Assert.True(player.Quests.Single(q => q.Quest == FirstSteps[^1]).Day <= 5, string.Join(", ", player.Quests));
        Assert.Empty(player.Sim.Quests!.First);
        Assert.Null(player.Sim.GuideTile);
        Assert.NotEmpty(days);
    }

    [Fact]
    public void Every_first_step_with_a_place_shows_it()
    {
        Simulation sim = Stocked(("go", 60), ("rom", 40));
        SoViec book = sim.State.SoViecList.Single();
        foreach (NhiemVu step in Data.NhiemVu.Values.Where(q => q.Chuong == 0))
        {
            Assert.Equal(step.Id, sim.Quests!.Next!.Def.Id);
            // Chưa có gì để tưới, để cất, để gặt, chưa có người để đón, hay đặt nhà ở đâu là tùy người chơi.
            bool hasPlace = step.Dich is { Loai: RuleIds.QuaNgay } or { Loai: RuleIds.NoiChuyen, Ten: BaTo } or { Loai: RuleIds.Viec, Ten: "gieo" or "chat_cay" or "cat_co" };
            Assert.True(hasPlace == (sim.GuideTile != null), step.Id);
            book.XongList.Add(step.Id);
        }
    }

    /// <summary>Bản lưu từ trước khi có sổ: không bắt người chơi cũ học lại, không báo một loạt tin, không thưởng dồn.</summary>
    [Fact]
    public void Old_save_opens_a_quiet_book()
    {
        Simulation sim = Stocked();
        Put(sim, "chuong_ga", new Tile(24, 14));
        sim.Execute(new Sleep());
        sim.State.SoViecList.Clear();
        string old = GameStateJson.ToJson(sim.State).Replace("\"phien_ban\":15", "\"phien_ban\":14");
        Assert.DoesNotContain("so_viec", old);
        Simulation loaded = new(Data, GameStateJson.FromJson(old));
        Assert.Empty(loaded.Quests!.First);
        Assert.True(loaded.Quests.Village.Single(q => q.Def.Id == "chuong_ga").IsDone);
        Assert.False(loaded.Quests.Village.Single(q => q.Def.Id == "kho_thoc").IsDone);
        loaded.Step(default);
        Assert.DoesNotContain(loaded.DrainEvents(), e => e is QuestDone or FirstStepsDone);
        StateCheck.Run(Data, loaded.State);
    }

    // ---- Việc của làng ----

    [Fact]
    public void Village_goals_open_with_the_level_and_unfinished_ones_stay()
    {
        Simulation sim = Learned();
        Assert.Equal(Data.NhiemVu.Values.Where(q => q is { Chuong: 1, Don: null }).Select(q => q.Id), sim.Quests!.Village.Select(q => q.Def.Id));
        Put(sim, "chuong_ga", new Tile(24, 14));
        sim.DrainEvents();
        sim.Execute(new Sleep());
        Assert.Contains(new QuestDone("chuong_ga"), sim.DrainEvents());
        Assert.True(sim.Quests.Village.Single(q => q.Def.Id == "chuong_ga").IsDone);
    }

    [Fact]
    public void Rumours_come_a_few_at_a_time_and_end_when_the_player_finds_out()
    {
        Simulation sim = Learned();
        Assert.InRange(sim.Quests!.Rumours.Count, 1, Data.CanBang.SoViec!.LoiDon);
        Assert.DoesNotContain(sim.Quests.Village, q => q.Def.Don != null);
        string fish = Data.NhiemVu.Values.Single(q => q.Dich.Ten == RuleIds.CaMua).Id;
        Assert.DoesNotContain(fish, sim.Quests.Rumours.Select(r => r.Id));   // người kể chưa về làng thì chưa có ai mà đồn
        Put(sim, "nha_tranh", new Tile(3, 9));
        sim.Execute(new Sleep());
        Assert.Contains(fish, sim.Quests!.Rumours.Select(r => r.Id));

        // Cá thường thì chưa đúng con trong lời đồn, con chỉ cắn ngày mưa mới đúng.
        SoViec book = sim.State.SoViecList.Single();
        book.DemList.Add(new DemViec(RuleIds.CauCa, 9));
        sim.DrainEvents();
        sim.Execute(new Sleep());
        Assert.Contains(fish, sim.Quests!.Rumours.Select(r => r.Id));
        book.DemList.Add(new DemViec($"{RuleIds.CauCa}.{RuleIds.CaMua}", 1));
        sim.Execute(new Sleep());
        Assert.Contains(new QuestDone(fish), sim.DrainEvents());
        Assert.DoesNotContain(fish, sim.Quests!.Rumours.Select(r => r.Id));
    }

    // ---- Việc hôm nay ----

    [Fact]
    public void Daily_tasks_are_new_each_morning_doable_and_free_to_skip()
    {
        Simulation sim = Learned();
        HashSet<string> seen = [];
        string[] yesterday = [];
        for (int day = 0; day < 12; day++)
        {
            sim.Execute(new Sleep());
            string[] today = [.. sim.Quests!.Today.Select(t => t.Def.Id)];
            if (sim.State.Ngay < Data.CanBang.SoViec!.TuNgay)
            {
                Assert.Empty(today);
                continue;
            }
            Assert.InRange(today.Length, 1, Data.CanBang.SoViec.MoiNgay);
            Assert.All(sim.Quests.Today, t => Assert.Contains(sim.State.DanLang, v => v.Loai == t.Def.Nguoi));
            Assert.False(today.Order().SequenceEqual(yesterday.Order()), $"Ngày {sim.State.Ngay}: {string.Join(", ", today)}");
            StateCheck.Run(Data, sim.State);
            seen.UnionWith(today);
            yesterday = today;
        }
        Assert.True(seen.Count >= 4, string.Join(", ", seen));
        Assert.Empty(sim.State.ThanThiet);   // bỏ qua cả mười ngày cũng không ai buồn
    }

    [Fact]
    public void Finished_task_brings_people_closer_once()
    {
        Simulation sim = Learned();
        sim.State.Ngay = 5;
        SoViec book = sim.State.SoViecList.Single();
        ViecNgay task = Data.ViecNgay["bieu_qua"];
        book.NgayGoiY = 5;
        book.HomNayList.Add(new ViecHomNay(task.Id, Goc: 0, Xong: false));
        MeetBaTo(sim);
        sim.State.NguoiChoi.Tay = new SoHang("oc", 1);
        Assert.Equal(Result.OK, sim.Execute(new GiveGift("oc")));
        Assert.Equal([new DailyTaskDone(task.Id)], sim.DrainEvents().OfType<DailyTaskDone>());
        Assert.Equal(Data.CanBang.ThanThiet.DiemThich + Data.CanBang.SoViec!.Diem, sim.State.ThanThiet.Single().Diem);
        Assert.True(sim.Quests!.Today.Single().IsDone);
        sim.Step(default);
        Assert.Empty(sim.DrainEvents().OfType<DailyTaskDone>());
    }

    /// <summary>Mỗi người dân đều có việc để gợi ý, và việc nào cũng có lúc làm được.</summary>
    [Fact]
    public void Everyone_suggests_something() => Assert.Equal(Data.DanLang.Keys.Order(), Data.ViecNgay.Values.Select(t => t.Nguoi).Distinct().Order());

    // ---- Việc chung ----

    [Fact]
    public void Heard_story_opens_a_project_and_gifts_put_the_thing_in_the_village()
    {
        Simulation sim = Learned(("go", 50), ("rom", 50));
        sim.State.Xu = 100;
        ViecChung project = Data.ViecChung[Lamp];
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Contribute(Lamp, RuleIds.Xu)));
        Hear(sim, LampStory);
        Assert.True(sim.Quests!.Projects.Single(p => p.Def.Id == Lamp).IsOpen);

        Assert.Equal(Result.OK, sim.Execute(new Contribute(Lamp, "go")));
        Assert.Equal(50 - project.Can["go"], sim.InStock("go"));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Contribute(Lamp, "go")));   // đủ gỗ rồi
        Assert.Equal(Result.OK, sim.Execute(new Contribute(Lamp, RuleIds.Xu)));
        Assert.Equal(100 - Data.CanBang.SoViec!.LoXu, sim.State.Xu);
        Assert.Equal(Result.OK, sim.Execute(new Contribute(Lamp, RuleIds.Xu)));
        Assert.Equal(40, sim.State.Xu);
        sim.DrainEvents();
        int before = sim.State.ThanThiet.Single(t => t.Nguoi == BaTo).Diem;   // nghe trọn chuyện cũng là một việc của làng
        Assert.Equal(Result.OK, sim.Execute(new Contribute(Lamp, "rom")));
        Assert.Contains(new ProjectFunded(Lamp), sim.DrainEvents());
        Assert.Equal(before + project.Diem, sim.State.ThanThiet.Single(t => t.Nguoi == BaTo).Diem);   // chú Kha chưa về nên chưa có ai mà thân
        Assert.DoesNotContain(sim.State.CongTrinh, c => c.Loai == Lamp);

        string saved = GameStateJson.ToJson(sim.State);
        Assert.Equal(saved, GameStateJson.ToJson(GameStateJson.FromJson(saved)));
        sim.Execute(new Sleep());
        TrangThaiCongTrinh lamp = sim.State.CongTrinh.Single(c => c.Loai == Lamp);
        Assert.Contains(new ProjectBuilt(Lamp, lamp.Id), sim.DrainEvents());
        Assert.True(sim.Quests.Projects.Single(p => p.Def.Id == Lamp).IsBuilt);
        Assert.Contains("viec_chung_dau", sim.State.SoViec!.Single().Xong);
        sim.Execute(new Sleep());
        Assert.Single(sim.State.CongTrinh, c => c.Loai == Lamp);
        StateCheck.Run(Data, sim.State);
    }

    [Fact]
    public void Goods_kept_back_are_not_given_away()
    {
        Simulation sim = Learned(("go", 20));
        Hear(sim, LampStory);
        sim.State.GiuLaiList.Add(new MucGiu(sim.State.LangId, "go", 15));
        Assert.Equal(Result.OK, sim.Execute(new Contribute(Lamp, "go")));
        Assert.Equal(15, sim.InStock("go"));
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Execute(new Contribute(Lamp, "go")));
        Assert.Equal(Result.THIEU_XU, sim.Execute(new Contribute(Lamp, RuleIds.Xu)));
    }

    /// <summary>Cả chín món đứng được trong làng thật cùng lúc, không chắn lối ai, không bị cây che, và dời được như mọi món đồ khác.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void All_projects_find_a_place_and_can_be_moved(bool together)
    {
        GameData data = together ? GameData.Load(RealData.TogetherFiles()) : Data;
        Simulation sim = Simulation.NewGame(data);
        sim.State.SoViecList.Single().XongList.AddRange(data.NhiemVu.Keys);
        foreach (ViecChung project in data.ViecChung.Values)
        {
            Hear(sim, project.Mach, data);
            sim.State.SoViecList.Single().GopList.AddRange(project.Can.Select(c => new DaGopViec(project.Id, c.Key, c.Value)));
        }
        sim.Execute(new Sleep());
        Assert.Equal(data.ViecChung.Keys.Order(), sim.State.CongTrinh.Where(c => data.ViecChung.ContainsKey(c.Loai)).Select(c => c.Loai).Order());
        StateCheck.Run(data, sim.State);
        foreach (TrangThaiCongTrinh thing in sim.State.CongTrinh.Where(c => data.ViecChung.ContainsKey(c.Loai)))
            Assert.DoesNotContain(data.CongTrinh[thing.Loai].FootprintAt(thing.O), t => sim.Map.ResourceAt(new Tile(t.X, t.Y + 1))?.Di == false || sim.Map.ResourceAt(new Tile(t.X, t.Y + 2))?.Di == false);
        TrangThaiCongTrinh lamp = sim.State.CongTrinh.Single(c => c.Loai == Lamp);
        Tile free = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => sim.Check(new MoveBuilding(lamp.Id, t)) == Result.OK);
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(lamp.Id, free)));
        Assert.Equal(free, sim.State.CongTrinh.Single(c => c.Loai == Lamp).O);
    }

    /// <summary>Mỗi chuyện kể xong đều để lại một món, nên nghe chuyện nào cũng có chỗ tiêu.</summary>
    [Fact]
    public void Every_story_leaves_something() =>
        // Chuyện cái sạp còn dở tới bước 7 (Rừng già) nên chưa để lại món gì trong làng.
        Assert.Equal(Data.MachChuyen.Keys.Where(k => k != "sap_vang").Order(), Data.ViecChung.Values.Select(p => p.Mach).Order());

    // ---- Cả tuần đầu ----

    /// <summary>Hai tuần đầu xu còn ít, nên việc chung chỉ mới mở ra, không giành vật liệu của công trình.</summary>
    [Fact]
    public void Two_weeks_with_the_book_have_a_steady_flow_of_small_goals()
    {
        (List<PlayedDay> days, AutoPlayer player) = Played(14);
        string report = $"{string.Join(", ", player.Quests)}; {player.TasksDone} việc hôm nay\n{PlaythroughTests.Report(days)}";
        Assert.Contains(player.Sim.Quests!.Projects, p => p.IsOpen);
        Assert.True(player.Quests.Select(q => q.Day).Distinct().Count() >= 7, report);
        Assert.True(player.TasksDone >= 8, report);
        Assert.Contains(days, d => d.News.Contains("làng cấp 2"));
        StateCheck.Run(Data, player.Sim.State);
    }

    // ---- Dựng tình huống ----

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, Lazy<(List<PlayedDay>, AutoPlayer)>> Runs = [];

    private static (List<PlayedDay> Days, AutoPlayer Player) Played(int days) => Runs.GetOrAdd(days, n => new(() =>
    {
        AutoPlayer player = new(Data, PlaythroughTests.Newcomer, YearPlaythroughTests.BuildOrder, joinsEvenings: true);
        return (player.Play(n), player);
    })).Value;

    /// <summary>Ván mới mà người chơi đã qua các việc đầu tiên.</summary>
    private static Simulation Learned(params (string Item, int Amount)[] goods)
    {
        Simulation sim = Stocked(goods);
        sim.State.SoViecList.Single().XongList.AddRange(FirstSteps);
        return sim;
    }

    private static void MeetBaTo(Simulation sim)
    {
        Tile seat = sim.State.DanLang.Single(v => v.Loai == BaTo).O;
        Tile stand = Paths.Neighbors(seat).First(sim.Map.IsWalkable);
        sim.PutPlayer(stand.X, stand.Y, stand.X < seat.X ? Huong.Phai : stand.X > seat.X ? Huong.Trai : stand.Y < seat.Y ? Huong.Xuong : Huong.Len);
    }

    private static void SowOne(Simulation sim)
    {
        Tile field = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => sim.Map.GroundAt(t) is { Gieo: true, Ngap: false } && sim.State.Ruong.All(c => c.O != t));
        sim.PutPlayer(field.X, field.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gieo, sim.PressE());
    }

    /// <summary>Đã nghe trọn một chuyện từ hôm trước.</summary>
    private static void Hear(Simulation sim, string thread, GameData? data = null) =>
        sim.State.ChuyenDaNgheList.Add(new DaNgheChuyen(sim.State.LangId, thread, (data ?? Data).MachChuyen[thread].Ky.Count, Ngay: 0));
}

internal static class QuestTestSteps
{
    /// <summary>Chào bà Tơ rồi xem sổ chỉ đi đâu tiếp.</summary>
    public static Tile GuideAfterGreeting(this Simulation sim)
    {
        Tile seat = sim.State.DanLang.Single(v => v.Loai == "ba_to").O;
        Tile stand = Paths.Neighbors(seat).First(sim.Map.IsWalkable);
        sim.PutPlayer(stand.X, stand.Y, stand.X < seat.X ? Huong.Phai : stand.X > seat.X ? Huong.Trai : stand.Y < seat.Y ? Huong.Xuong : Huong.Len);
        sim.Execute(new GreetVillager());
        Assert.True(sim.GuideTile is { } field && sim.Map.GroundAt(field).Gieo);
        return sim.GuideTile!.Value;
    }
}
