using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Công cụ được tặng, câu cá, cua ốc: mục 3 của MILESTONE_3_PLAN.md, trên dữ liệu thật.</summary>
public class FishingTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly Tile Bank = new(35, 6);

    /// <summary>Đứng ở bờ sông trong làng, quay mặt ra nước.</summary>
    private static Simulation AtTheRiver(bool withRod = true)
    {
        Simulation sim = Simulation.NewGame(Data);
        if (withRod) sim.State.CongCuList.Add("can_cau");
        Tile bank = Bank;
        while (sim.Map.IsWalkable(bank with { X = bank.X + 1 })) bank = bank with { X = bank.X + 1 };
        sim.PutPlayer(bank.X, bank.Y, Huong.Phai);
        return sim;
    }

    private static Result Press(Simulation sim) => sim.Execute(new Interact());

    private static void WaitForBite(Simulation sim)
    {
        while (!sim.State.NguoiChoi.CauCa!.IsBiting()) sim.Step(default);
    }

    [Fact]
    public void Without_the_rod_the_game_says_which_tool_is_missing()
    {
        Simulation sim = AtTheRiver(withRod: false);
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.THIEU_CONG_CU, Press(sim));
        Assert.Equal("can_cau", sim.MissingTool());
        Assert.Null(sim.State.NguoiChoi.CauCa);
    }

    [Fact]
    public void A_fish_is_caught_only_while_the_float_is_under()
    {
        Simulation sim = AtTheRiver();
        Assert.Equal(RuleIds.CauCa, sim.PeekInteract()?.ActionId);
        Press(sim);
        Assert.Equal(RuleIds.ChoCa, sim.PeekInteract()?.ActionId);

        Press(sim);                                          // bấm sớm: thả lại, không mất gì
        Assert.Equal(2, sim.State.NguoiChoi.SoLanCau);
        Assert.Null(sim.State.NguoiChoi.Tay);

        WaitForBite(sim);
        Assert.Equal(RuleIds.GiatCan, sim.PeekInteract()?.ActionId);
        sim.Wait(Data.CanBang.BuocMoiGiay);                  // chậm mất một giây: cũng thả lại
        Assert.Equal(3, sim.State.NguoiChoi.SoLanCau);
        Assert.False(sim.State.NguoiChoi.CauCa!.IsBiting());

        WaitForBite(sim);
        string fish = sim.State.NguoiChoi.CauCa.Mon;
        sim.DrainEvents();
        Assert.Equal(Result.OK, Press(sim));
        Assert.Equal(new SoHang(fish, 1), sim.State.NguoiChoi.Tay);
        Assert.Null(sim.State.NguoiChoi.CauCa);
        Assert.Contains(sim.DrainEvents(), e => e is FishCaught(var caught, _) && caught == fish);
    }

    [Fact]
    public void Walking_away_or_sleeping_winds_the_line_in()
    {
        Simulation sim = AtTheRiver();
        Press(sim);
        sim.Step(new MoveInput(-1, 0));
        Assert.Null(sim.State.NguoiChoi.CauCa);

        sim = AtTheRiver();
        Press(sim);
        sim.Execute(new Sleep());
        Assert.Null(sim.State.NguoiChoi.CauCa);
        Assert.Equal(0, sim.State.NguoiChoi.SoLanCau);
    }

    [Fact]
    public void Hands_full_of_something_else_cannot_fish()
    {
        Simulation sim = AtTheRiver();
        sim.State.NguoiChoi.Tay = new SoHang("go", 3);
        Assert.Equal(Result.TAY_BAN, Press(sim));
        sim.State.NguoiChoi.Tay = new SoHang("ca_ro", sim.CarryLimit);
        Assert.Equal(Result.TAY_BAN, Press(sim));
        sim.State.NguoiChoi.Tay = new SoHang("ca_ro", 1);
        Assert.Equal(Result.OK, Press(sim));
    }

    [Fact]
    public void Another_kind_of_fish_lands_at_the_feet()
    {
        Simulation sim = AtTheRiver();
        sim.State.NguoiChoi.Tay = new SoHang("ca_chep", 1);
        Press(sim);
        WaitForBite(sim);
        string fish = sim.State.NguoiChoi.CauCa!.Mon;         // buổi sáng nên không phải cá chép
        Press(sim);
        Assert.Equal(new SoHang("ca_chep", 1), sim.State.NguoiChoi.Tay);
        Assert.Contains(sim.Region.Dong, d => d.Mon == fish && d.So == 1);
    }

    [Fact]
    public void Same_keys_catch_the_same_fish_even_after_a_reload_mid_bite()
    {
        Simulation played = AtTheRiver();
        Press(played);
        WaitForBite(played);
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(played.State)));
        foreach (Simulation sim in (Simulation[])[played, loaded])
            for (int i = 0; i < 5; i++)
            {
                Press(sim);                                   // giật, rồi thả lại
                Press(sim);
                WaitForBite(sim);
            }
        Assert.Equal(GameStateJson.ToJson(played.State), GameStateJson.ToJson(loaded.State));
    }

    [Theory]
    [InlineData(7, false, "ca_ro", "ca_diec")]
    [InlineData(13, false, "ca_ro")]
    [InlineData(18, false, "ca_ro", "ca_chep")]
    [InlineData(24, false, "ca_ro", "ca_chep")]
    [InlineData(7, true, "ca_ro", "ca_diec", "ca_tre")]
    public void Each_hour_and_weather_has_its_own_fish(int hour, bool rain, params string[] expected) =>
        Assert.Equal(expected, Data.Ca.Where(f => f.Bites("song", "xuan", new ClockTime(hour * 60), rain)).Select(f => f.Mon).Order(StringComparer.Ordinal).OrderBy(m => Array.IndexOf(expected, m)));

    [Fact]
    public void A_rainy_day_really_gives_the_rain_fish()
    {
        Simulation sim = AtTheRiver();
        while (!sim.IsRaining) sim.Execute(new Sleep());
        HashSet<string> seen = [];
        Tile at = new((int)AtTheRiver().State.NguoiChoi.X, Bank.Y);
        sim.PutPlayer(at.X, at.Y, Huong.Phai);
        for (int i = 0; i < 30; i++)
        {
            Press(sim);
            seen.Add(sim.State.NguoiChoi.CauCa!.Mon);
        }
        Assert.Contains("ca_tre", seen);
    }

    [Fact]
    public void Crabs_and_snails_move_every_night_and_never_run_out()
    {
        foreach (BanDo map in Data.BanDo.Values)
        {
            Tile[] spots = [.. map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => Data.TaiNguyen.Values.Any(r => r is { MocLai.Phan: not null, CanCongCu: not null } && r.KyHieu == map.Nen[t.Y][t.X]))];
            if (spots.Length == 0) continue;   // đồi tre không có nước; vùng chỉ có vài chỗ thì lâu lâu được trùng
            HashSet<Tile> yesterday = [], ever = [];
            for (int day = 1; day <= 56; day++)
            {
                HashSet<Tile> today = [.. spots.Except(ResourceSystem.EmptySpots(Data, map, day))];
                Assert.Equal(Math.Ceiling(spots.Length * 0.4), today.Count);
                Assert.False(spots.Length > 12 && today.SetEquals(yesterday), $"{map.Id}: ngày {day} y như hôm trước.");
                ever.UnionWith(today);
                yesterday = today;
            }
            Assert.Equal(spots.Length, ever.Count);
        }
    }

    [Fact]
    public void Catching_them_all_today_leaves_as_many_tomorrow()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.CongCuList.Add("gio");
        for (int day = 1; day <= 3; day++)
        {
            Tile[] crabs = Crabs(sim);
            Assert.Equal(4, crabs.Length);
            foreach (Tile t in crabs)
            {
                sim.PutPlayer(t.X, t.Y - 1, Huong.Xuong);
                sim.State.NguoiChoi.Tay = null;
                Assert.Equal("bat", sim.PeekInteract()?.ActionId);
                sim.PressE();
            }
            Assert.Empty(Crabs(sim));
            sim.Region.Dong.ToArray().ToList().ForEach(d => sim.State.Vung[0].DongList.Remove(d));
            sim.Execute(new Sleep());
        }

        static Tile[] Crabs(Simulation sim) => [.. new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).Where(t => sim.Map.ResourceAt(t)?.Id == "cho_cua")];
    }

    [Fact]
    public void A_crab_tile_is_still_a_paddy_for_someone_without_the_basket()
    {
        Simulation sim = Simulation.NewGame(Data);
        Tile crab = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => sim.Map.ResourceAt(t)?.Id == "cho_cua");
        sim.State.NguoiChoi.TuiList.Add(new SoHang("ma_lua", 5));
        sim.PutPlayer(crab.X, crab.Y - 1, Huong.Xuong);
        Assert.Equal(RuleIds.Gieo, sim.PeekInteract()?.ActionId);
    }

    [Fact]
    public void Tools_come_from_people_some_days_after_they_move_in()
    {
        Simulation sim = Simulation.NewGame(Data);
        Tile seat = new(20, 13);
        sim.State.Vung[0].DanLangList.Add(new TrangThaiDanLang("chu_kha", 1, seat, seat, 0, moiVe: false, viec: null, ngayVe: 2));
        StandBeside();
        Assert.Null(sim.TalkHere()!.Tool);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new TakeTool("can_cau")));
        while (sim.State.Ngay < 4) sim.Execute(new Sleep());
        StandBeside();
        Assert.Equal("can_cau", sim.TalkHere()!.Tool);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new TakeTool("gio")));
        Assert.Equal(Result.OK, sim.Execute(new TakeTool("can_cau")));
        Assert.Contains(new ToolGiven("chu_kha", "can_cau"), sim.DrainEvents());
        Assert.Null(sim.TalkHere()!.Tool);
        Assert.Equal(["can_cau"], sim.State.CongCu);

        void StandBeside()
        {
            // Sáng ra người đó còn ở trong nhà, hoặc đang đi: chờ tới lúc gặp được.
            for (int tries = 0; tries < 200; tries++, sim.Wait(60))
            {
                FaceKha();
                if (sim.TalkHere() != null) return;
            }
            Assert.Fail("Không gặp được chú Kha.");
        }

        void FaceKha()
        {
            Tile at = sim.State.Vung[0].DanLang.First(v => v.Loai == "chu_kha").O;
            Tile side = Paths.Neighbors(at).First(sim.Map.IsWalkable);
            sim.PutPlayer(side.X, side.Y, side.X < at.X ? Huong.Phai : side.X > at.X ? Huong.Trai : side.Y < at.Y ? Huong.Xuong : Huong.Len);
        }
    }

    /// <summary>Thêm công cụ và việc cần nó chỉ là sửa JSON.</summary>
    [Fact]
    public void A_new_tool_needs_only_json()
    {
        Dictionary<string, string> files = RealData.Files();
        files["data/cong_cu.json"] = files["data/cong_cu.json"].Replace("\n]", ",\n{\"id\": \"liem\", \"co_san\": false}\n]");
        files["data/dan_lang/co_may.json"] = files["data/dan_lang/co_may.json"].Replace("\"tang\": [", "\"tang\": [{\"cong_cu\": \"liem\", \"sau_ngay\": 0}, ");
        files["data/tai_nguyen.json"] = files["data/tai_nguyen.json"].Replace("\"ra\": {\"rom\": 2}", "\"ra\": {\"rom\": 2}, \"can_cong_cu\": \"liem\"");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        Tile grass = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)).First(t => sim.Map.ResourceAt(t)?.Id == "co_tranh" && sim.Map.IsWalkable(t with { Y = t.Y + 1 }) && sim.Map.ResourceAt(t with { Y = t.Y + 1 }) == null);
        sim.PutPlayer(grass.X, grass.Y + 1, Huong.Len);
        Assert.Equal(Result.THIEU_CONG_CU, Press(sim));
        sim.State.CongCuList.Add("liem");
        Assert.Equal(Result.OK, Press(sim));
    }

    [Theory]
    [InlineData("data/dan_lang/chu_kha.json", "{\"cong_cu\": \"can_cau\", \"sau_ngay\": 2}", "", "co_san")]               // không ai tặng
    [InlineData("data/ca.json", "\"he_so\": 5}", "\"he_so\": 5, \"mua_roi\": true}", "Không loài nào")]                // trưa nắng không có con nào
    [InlineData("data/ca.json", "\"nuoc\": [\"song\", \"suoi\"], \"mua\": [\"xuan\", \"ha\", \"thu\"], \"he_so\": 5", "\"nuoc\": [\"co\"], \"mua\": [\"xuan\", \"ha\", \"thu\"], \"he_so\": 5", "nuoc")]
    [InlineData("data/tai_nguyen.json", "\"nen\": \"ruong_nuoc\", \"viec\": \"bat\", \"ra\": {\"cua\": 1}, \"moc_lai\": {\"so_dem\": 1, \"phan\": 0.4}", "\"nen\": \"ruong_nuoc\", \"viec\": \"bat\", \"ra\": {\"cua\": 1}, \"moc_lai\": {\"so_dem\": 1, \"phan\": 4}", "phan")]
    public void Bad_data_is_caught(string file, string find, string replace, string expected)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(expected, Assert.Throws<DataException>(() => GameData.Load(files)).Message);
    }

    [Fact]
    public void Companions_fish_and_catch_without_getting_stuck()
    {
        GameData data = GameData.Load(RealData.TogetherFiles());
        Simulation sim = Simulation.NewGame(data, withCompanions: true);
        int fish = 0, caught = 0;
        for (int day = 1; day <= 4; day++)
        {
            for (int i = 0; i < 40000; i++)
            {
                sim.Step(default);
                foreach (IGameEvent e in sim.DrainEvents())
                {
                    Assert.IsNotType<CompanionStuck>(e);
                    if (e is CompanionDid { What: FishCaught }) fish++;
                    if (e is CompanionDid { What: ActionDone { ActionId: "bat" } }) caught++;
                }
            }
            sim.Execute(new Sleep());
            StateCheck.Run(data, sim.State);
        }
        Assert.True(fish >= 5 && caught >= 5, $"Bốn ngày câu {fish} con, bắt {caught} chỗ cua ốc.");
    }
}
