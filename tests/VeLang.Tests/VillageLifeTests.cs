using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Mốc 5 trên dữ liệu thật: chăm lúa, cả làng đổi công gặt, bữa cơm mới, chuyện nối kỳ, hình nhỏ trên đầu.</summary>
public class VillageLifeTests
{
    private const string Rice = "lua", Duck = "vit", Herding = "tha_vit", Draining = "thao_nuoc", Meal = "com_moi", Lamp = "ngon_den";
    private static readonly GameData Data = GameData.Load(RealData.Files());

    // ---- Chăm lúa ----

    [Theory]
    [InlineData(false, 4)]
    [InlineData(true, 6)]
    public void Each_care_adds_one_sheaf_and_skipping_it_costs_nothing(bool cared, int sheaves)
    {
        Simulation sim = Village(ducks: cared);
        Tile[] paddy = Paddy(sim, 8);
        Plant(sim, grown: 1, paddy);
        if (cared) Assert.Equal(Herding, Work(sim, paddy[0]));
        foreach (TrangThaiRuong crop in sim.State.RuongList) crop.Lon = 4;
        if (cared) Assert.Equal(Draining, Work(sim, paddy[0]));
        foreach (TrangThaiRuong crop in sim.State.RuongList) crop.Lon = Data.Cay[Rice].SoDemChin;
        Assert.Equal(RuleIds.Gat, Work(sim, paddy[0]));
        Assert.Equal(sheaves, sim.State.Dong.Where(d => d.Mon == "lua_tuoi").Sum(d => d.So));
    }

    [Fact]
    public void One_go_tends_the_whole_joined_field_once()
    {
        Simulation sim = Village(ducks: true);
        Tile[] paddy = Paddy(sim, 24);
        Plant(sim, grown: 1, paddy);
        Assert.Equal(Herding, Work(sim, paddy[0]));
        Assert.All(sim.State.Ruong, c => Assert.Equal([Herding], c.DaCham));
        Assert.NotEqual(Herding, sim.PeekInteract()?.ActionId);
        Assert.Equal(paddy.Length, sim.State.Ruong.Count);
    }

    [Fact]
    public void Without_ducks_nobody_is_asked_to_herd_them()
    {
        Simulation sim = Village();
        Tile[] paddy = Paddy(sim, 8);
        Plant(sim, grown: 1, paddy);
        sim.PutPlayer(paddy[0].X, paddy[0].Y, Huong.Xuong);
        Assert.NotEqual(Herding, sim.PeekInteract()?.ActionId);
    }

    /// <summary>Cô Mây lùa vịt, bác Điền tháo nước, người chơi không phải nhớ gì.</summary>
    [Fact]
    public void Villagers_tend_the_rice_and_the_ducks_stay_in_the_paddy()
    {
        Simulation sim = Village(ducks: true, people: ["chu_kha", "co_may", "bac_dien"]);
        DryMorning(sim);
        Tile[] paddy = Paddy(sim, 24);
        Plant(sim, grown: 1, paddy);
        sim.Wait(StepAt(10));
        Assert.All(sim.State.Ruong, c => Assert.Contains(Herding, c.DaCham!));
        TrangThaiVatNuoi duck = sim.State.VatNuoi.First(a => a.Loai == Duck);
        Assert.Contains(sim.PlaceOf(duck)!.Value, paddy);
        sim.Wait(StepAt(22) - sim.State.BuocTrongNgay);
        Assert.Null(sim.PlaceOf(duck));

        foreach (TrangThaiRuong crop in sim.State.RuongList) crop.Lon = 4;
        DryMorning(sim);
        foreach (TrangThaiRuong crop in sim.State.RuongList) crop.Lon = 4;
        sim.Wait(StepAt(11));
        Assert.All(sim.State.Ruong, c => Assert.Contains(Draining, c.DaCham!));
    }

    // ---- Đổi công ----

    [Fact]
    public void Ripe_rice_calls_the_whole_village_to_the_field_and_nothing_is_lost()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may", "bac_dien", "anh_doan"]);
        Tile[] paddy = RipeMorning(sim, 24);
        Assert.Contains(sim.DrainEvents(), e => e is SharedHarvestCalled { People: 5 });
        Assert.True(sim.IsSharedHarvest);
        sim.Wait(StepAt(7) - sim.State.BuocTrongNgay);
        Assert.True(sim.Region.DanLang.Count(v => sim.PoseOf(v)?.Kind == RuleIds.Gat) >= 3);
        Assert.Contains(sim.Region.DanLang, v => v.Loai == "ba_to" && paddy.Contains(v.O));

        sim.Wait(StepAt(11) - sim.State.BuocTrongNgay);
        Assert.False(sim.IsSharedHarvest);
        Assert.Contains(sim.DrainEvents(), e => e is SharedHarvestDone);
        Assert.Empty(sim.State.Ruong);
        Assert.Equal(paddy.Length * Data.Cay[Rice].Ra["lua_tuoi"], sim.State.Total("lua_tuoi") + sim.State.Total("thoc"));
    }

    /// <summary>Người chơi vẫn gặt được cùng lúc, và cả làng xong trước trưa dù người chơi đứng yên.</summary>
    [Fact]
    public void The_player_can_join_in()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may"]);
        Tile[] paddy = RipeMorning(sim, 8);
        Assert.Equal(RuleIds.Gat, Work(sim, paddy[^1]));
        sim.Wait(StepAt(9));
        Assert.Empty(sim.State.Ruong);
    }

    [Theory]
    [InlineData(5, 2)] // ít lúa thì ai làm việc nấy
    [InlineData(8, 1)] // ít người
    public void A_small_field_or_a_small_village_harvests_as_usual(int tiles, int people)
    {
        Simulation sim = Village(people: [.. new[] { "chu_kha", "co_may" }.Take(people)]);
        RipeMorning(sim, tiles);
        Assert.False(sim.IsSharedHarvest);
        Assert.Null(sim.Region.VuGat);
    }

    [Fact]
    public void After_the_harvest_the_player_invites_everyone_once()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may"]);
        RipeMorning(sim, 8);
        Tile place = Gathering(sim);
        sim.PutPlayer(place.X, place.Y, Huong.Len);
        Assert.NotEqual(RuleIds.MoiCom, sim.PeekInteract()?.ActionId);   // còn đang gặt
        sim.Wait(StepAt(10));
        sim.State.DongList.Clear();
        sim.PutPlayer(place.X, place.Y, Huong.Len);
        foreach (TrangThaiVung region in sim.State.VungList)
            foreach (TrangThaiCongTrinh store in region.CongTrinhList.Where(c => c.Ton != null))
                foreach (string item in (string[])["gao", "thoc", "ngo"]) store.TonKho![item] = 0;
        Assert.Null(sim.SharedMeal);
        Assert.Equal(Result.THIEU_COM, sim.Execute(new Interact()));
        Assert.Null(sim.Region.VuGat!.NgayCom);

        sim.State.CongTrinh[1].TonKho!["gao"] = 5;
        Assert.Equal(RuleIds.MoiCom, sim.PeekInteract()?.ActionId);
        int before = sim.State.ThanThiet.FirstOrDefault(p => p.Nguoi == "co_may")?.Diem ?? 0;
        sim.PressE();
        Assert.Equal(1, sim.State.Total("gao"));
        Assert.True((sim.State.ThanThiet.FirstOrDefault(p => p.Nguoi == "co_may")?.Diem ?? 0) > before);
        Assert.Contains(sim.DrainEvents(), e => e is MealPlanned { Tonight: true });
        Assert.NotEqual(RuleIds.MoiCom, sim.PeekInteract()?.ActionId);

        Assert.Null(sim.Festival);
        sim.Wait(StepAt(18) - sim.State.BuocTrongNgay);
        Assert.Equal(Meal, sim.Festival?.Def.Id);
        Assert.All(sim.Region.DanLang, v => Assert.True(sim.IsCelebrating(v)));
        Assert.NotEmpty(sim.Festival!.Things);
        sim.Execute(new Sleep());
        Assert.Null(sim.Festival);
    }

    [Fact]
    public void A_late_invitation_waits_for_the_next_dry_evening()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may"]);
        RipeMorning(sim, 8);
        sim.Wait(StepAt(20) - sim.State.BuocTrongNgay);
        sim.State.DongList.Clear();
        sim.State.CongTrinh[1].TonKho!["gao"] = 5;
        Tile place = Gathering(sim);
        sim.PutPlayer(place.X, place.Y, Huong.Len);
        sim.PressE();
        Assert.Contains(sim.DrainEvents(), e => e is MealPlanned { Tonight: false });
        int day = sim.Region.VuGat!.NgayCom!.Value;
        while (sim.State.Ngay < day) sim.Execute(new Sleep());
        Assert.False(sim.IsRaining);
        sim.Wait(StepAt(18));
        Assert.Equal(Meal, sim.Festival?.Def.Id);
    }

    // ---- Chuyện nối kỳ ----

    [Fact]
    public void A_story_is_told_one_part_an_evening_only_while_the_player_listens()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may"]);
        DryMorning(sim);
        Tile place = Gathering(sim);
        sim.PutPlayer(place.X, place.Y + 20 < sim.Map.Rows ? place.Y + 14 : place.Y - 14, Huong.Len);
        sim.Wait(StepAt(18));
        Assert.Null(sim.Story);
        Assert.Equal((Lamp, 1), (sim.WaitingStory!.ThreadId, sim.WaitingStory.Part));

        sim.PutPlayer(place.X, place.Y + 2, Huong.Len);
        sim.Wait(60);
        Assert.Equal(new StoryNow(Lamp, 1, 0, "ba_to"), sim.Story);
        sim.Wait(5 * 60);
        Assert.Equal(new StoryNow(Lamp, 1, 1, "chu_kha"), sim.Story);
        sim.PutPlayer(place.X, place.Y + 14, Huong.Len);
        sim.Wait(1);
        Assert.Null(sim.Story);                                       // đi giữa chừng thì tối nay ra lại vẫn được nghe từ đầu
        Assert.Null(sim.State.ChuyenDaNghe);

        Listen(sim, place);
        Assert.Equal([new DaNgheChuyen("lang_chinh", Lamp, 1, sim.State.Ngay)], sim.State.ChuyenDaNghe!);
        Assert.Null(sim.WaitingStory);                                // mỗi tối một kỳ
        DryMorning(sim);
        sim.Wait(StepAt(18));
        Assert.Equal((Lamp, 2), (sim.WaitingStory!.ThreadId, sim.WaitingStory.Part));
    }

    [Fact]
    public void Every_story_can_be_heard_to_the_end_and_no_two_are_forgotten_halfway()
    {
        Simulation sim = Village(people: [.. Data.DanLang.Keys.Where(id => id != "ba_to")], gate: true);
        HashSet<(string, int)> heard = [];
        for (int evening = 0; evening < 60 && heard.Count < Data.MachChuyen.Values.Where(m => m.Khi?.Hoi == null).Sum(m => m.Ky.Count); evening++)
        {
            sim.State.BuocTrongNgay = Data.CanBang.BuocMoiNgay - 1;   // buổi ngày và nửa đêm không có gì để xem
            DryMorning(sim);
            sim.State.BuocTrongNgay = StepAt(17);
            Tile place = Gathering(sim);
            sim.PutPlayer(place.X, place.Y + 1, Huong.Len);
            for (int i = 0; i < StepAt(8) && !sim.DrainEvents().Any(e => e is StoryHeard); i++) sim.Step(default);
            foreach (DaNgheChuyen part in sim.State.ChuyenDaNghe!) heard.Add((part.Mach, part.Ky));
            Assert.True(sim.State.ChuyenDaNghe!.Count(h => h.Ky < Data.MachChuyen[h.Mach].Ky.Count) <= Data.CanBang.KeChuyen!.MoCungLuc);
        }
        Assert.All(Data.MachChuyen.Values.Where(m => m.Khi?.Hoi == null), m => Assert.Contains((m.Id, m.Ky.Count), heard));
    }

    // ---- Hình nhỏ trên đầu ----

    [Fact]
    public void Heads_show_thirst_tiredness_and_joy_from_the_schedule_alone()
    {
        Simulation sim = Village(people: ["chu_kha", "co_may", "bac_dien", "anh_doan"]);
        DryMorning(sim);
        HashSet<string> seen = [];
        while (sim.State.BuocTrongNgay < StepAt(17))
        {
            sim.Wait(100);
            foreach (TrangThaiDanLang v in sim.Region.DanLang)
                if (sim.MoodOf(v) is { } mood) seen.Add(mood);
        }
        Assert.Equal(Data.CanBang.TamTrang!.Select(m => m.Id).Order(), seen.Order());
    }

    // ---- Lưu ----

    [Theory]
    [InlineData(8, false)]  // đang gặt chung
    [InlineData(17, true)]  // đang ăn cơm mới và nghe chuyện
    public void Saving_in_the_middle_changes_nothing(int hour, bool invite)
    {
        Simulation sim = Village(ducks: true, people: ["chu_kha", "co_may", "bac_dien"]);
        RipeMorning(sim, 16);
        if (invite)
        {
            sim.Wait(StepAt(12) - sim.State.BuocTrongNgay);
            sim.State.DongList.Clear();
            sim.State.CongTrinh[1].TonKho!["gao"] = 5;
            Tile place = Gathering(sim);
            sim.PutPlayer(place.X, place.Y, Huong.Len);
            Assert.Equal(RuleIds.MoiCom, sim.PressE());
        }
        sim.Wait(StepAt(hour) - sim.State.BuocTrongNgay);
        for (int i = 0; invite && sim.Story == null && i < 6000; i++) sim.Step(default);
        Assert.Equal(invite, sim.Story != null);
        Simulation reloaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
        StateCheck.Run(Data, reloaded.State);
        foreach (Simulation game in (Simulation[])[sim, reloaded])
        {
            game.Wait(3000);
            game.Execute(new Sleep());
            game.Wait(3000);
        }
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(reloaded.Snapshot()));
    }

    // ---- Dựng làng ----

    private static int StepAt(int hour) => LevelThreeTests.StepAt(hour);

    /// <summary>Làng nhỏ đã có quán nước, và những người này, mỗi căn nhà hai người.</summary>
    private static Simulation Village(bool ducks = false, bool gate = false, params string[] people)
    {
        Simulation sim = LevelThreeTests.Stocked(("ngo", 60));
        Put(sim, "quan_nuoc", 29, 10);
        if (gate) Put(sim, "cong_lang", 14, 25);
        if (ducks)
        {
            TrangThaiCongTrinh pond = Put(sim, "ao_ca", 6, 18);
            for (int i = 0; i < 2; i++) sim.Region.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, Duck, pond.Id, daAn: false));
        }
        foreach (string[] pair in people.Chunk(2))
        {
            TrangThaiCongTrinh home = Put(sim, "nha_tranh", 20, 25);
            foreach (string person in pair) LevelThreeTests.Move(sim, person, home);
        }
        return sim;
    }

    private static TrangThaiCongTrinh Put(Simulation sim, string id, int x, int y) => LevelThreeTests.Put(sim, id, new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0))
        .Where(t => LevelThreeTests.FitsFree(sim, id, t)).MinBy(t => ChoreSystem.Distance(t, new Tile(x, y))));

    private static Tile Gathering(Simulation sim)
    {
        TrangThaiCongTrinh stall = sim.Region.CongTrinh.Single(c => c.Loai == "quan_nuoc");
        return Data.CongTrinh[stall.Loai].AccessAt(stall.O);
    }

    private static Tile[] Paddy(Simulation sim, int tiles) =>
        [.. new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).Where(t => sim.Map.GroundAt(t) is { Gieo: true, Ngap: true }).Take(tiles)];

    private static void Plant(Simulation sim, int grown, IEnumerable<Tile> tiles) => sim.State.RuongList.AddRange(tiles.Select(t => new TrangThaiRuong(t, Rice, grown, daTuoi: false)));

    private static void DryMorning(Simulation sim)
    {
        do sim.Execute(new Sleep()); while (sim.IsRaining);
        sim.DrainEvents();
    }

    /// <summary>Sáng một ngày tạnh ráo, ruộng nước có chừng này ô lúa vừa chín đêm qua.</summary>
    private static Tile[] RipeMorning(Simulation sim, int tiles)
    {
        while (Rainy(sim.State.Ngay + 1)) sim.Execute(new Sleep());
        Tile[] paddy = Paddy(sim, tiles);
        Plant(sim, Data.Cay[Rice].SoDemChin, paddy);
        sim.State.BuocTrongNgay = Data.CanBang.BuocMoiNgay;           // đêm nay không ai kịp gặt trước
        sim.DrainEvents();
        sim.Execute(new Sleep());
        Assert.False(sim.IsRaining);
        return paddy;

        static bool Rainy(int day) => Data.ThoiTiet.NgayMua[Data.ThoiTiet.SeasonOf(day)].Contains(Data.ThoiTiet.DayOfSeason(day));
    }

    private static string? Work(Simulation sim, Tile t)
    {
        sim.PutPlayer(t.X, t.Y, Huong.Trai);
        for (Huong facing = Huong.Len; sim.PeekInteract()?.Tile != t && Enum.IsDefined(facing); facing++) sim.PutPlayer(t.X, t.Y, facing);
        return sim.PressE();
    }

    private static void Listen(Simulation sim, Tile place)
    {
        sim.PutPlayer(place.X, place.Y + 2, Huong.Len);
        for (int i = 0; i < 3000 && sim.State.ChuyenDaNghe == null; i++) sim.Step(default);
    }
}
