using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Phố chợ, mục 7 của MILESTONE_6_PLAN.md, trên đúng dữ liệu người chơi gặp.</summary>
public class TownTests
{
    private static readonly GameData Data = GameData.Load(RealData.TogetherFiles());
    private static readonly PhoCho Town = Data.PhoCho!;

    private static Simulation New()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.Xu = 2000;
        return sim;
    }

    /// <summary>Đứng ngay dưới một người ở phố, quay mặt vào họ.</summary>
    private static Stall Visit(Simulation sim, string person)
    {
        Tile at = Town.Nguoi.FirstOrDefault(p => p.Id == person)?.O ?? Town.Sap.O;
        sim.PutPlayer("lang_chinh", Town.Vung, at with { Y = at.Y + 1 });
        sim.State.NguoiChoi.Huong = Huong.Len;
        sim.Wait(600);
        if (sim.State.BuocTrongNgay < 3 * 60 * Data.CanBang.BuocMoiPhutGame) sim.Wait(3 * 60 * Data.CanBang.BuocMoiPhutGame);
        return sim.StallHere()!;
    }

    private static void SleepTo(Simulation sim, int day)
    {
        while (sim.State.Ngay < day) sim.Execute(new Sleep());
    }

    private static Ware Ware(Simulation sim, string id) => sim.StallHere()!.Wares.First(w => w.Id == id);

    private static int Store(Simulation sim, string item) => sim.State.Vung.First(v => v.VungId == "lang_cu").CongTrinh.Sum(c => c.Ton?.GetValueOrDefault(item) ?? 0);

    private static void Fill(Simulation sim, string item, int amount) =>
        sim.State.Vung.First(v => v.VungId == "lang_cu").CongTrinh.First(c => c.TonKho != null).TonKho![item] = amount;

    private static GameState RoundTrip(Simulation sim) => GameStateJson.FromJson(GameStateJson.ToJson(sim.State));

    [Fact]
    public void Real_data_has_every_text() => Assert.NotNull(DisplayData.Load(RealData.TogetherFiles(), Data));

    [Fact]
    public void The_road_west_leads_to_the_town_and_back()
    {
        Simulation sim = New();
        foreach (LoiDi way in Data.BanDo.Values.First(m => m.VungId == "lang_cu").LoiDi.Where(w => w.Vung == Town.Vung))
        {
            sim.PutPlayer("lang_chinh", "lang_cu", way.O with { X = way.O.X + 1 });
            for (int i = 0; i < 120 && sim.Region.VungId == "lang_cu"; i++) sim.Step(new MoveInput(-1, 0));
            Assert.Equal(Town.Vung, sim.Region.VungId);
            for (int i = 0; i < 240 && sim.Region.VungId == Town.Vung; i++) sim.Step(new MoveInput(1, 0));
            Assert.Equal("lang_cu", sim.Region.VungId);
        }
    }

    [Fact]
    public void Market_days_come_every_third_day_with_three_new_things_that_do_not_repeat_at_once()
    {
        Simulation sim = New();
        string[] Things() => [.. Visit(sim, "ba_xuyen").Wares.Where(w => w.Kind == "hang_la").Select(w => w.Key)];
        Assert.Empty(Things());
        Assert.Equal(3, sim.Town!.NextMarketDay);
        SleepTo(sim, 3);
        string[] first = Things();
        Assert.True(sim.Town!.IsMarketDay);
        Assert.Equal(3, first.Length);
        SleepTo(sim, 6);
        Assert.Empty(Things().Intersect(first));
    }

    [Fact]
    public void Haggling_stays_between_floor_and_asking_price_and_the_sulk_ends_next_day()
    {
        Simulation sim = New();
        Visit(sim, "ba_xuyen");
        SleepTo(sim, 3);
        Stall stall = Visit(sim, "ba_xuyen");
        Ware asked = stall.Wares.First(w => w.CanHaggle);
        double most = Town.Nguoi.First(p => p.Id == "ba_xuyen").BotToiDa;
        Simulation twin = new(Data, RoundTrip(sim));
        List<int> prices = [], again = [];
        for (int i = 0; i < 10 && Ware(sim, asked.Id).CanHaggle; i++)
        {
            Assert.Equal(Result.OK, sim.Execute(new Haggle(asked.Id)));
            twin.Execute(new Haggle(asked.Id));
            prices.Add(Ware(sim, asked.Id).Price);
            again.Add(Ware(twin, asked.Id).Price);
        }
        Assert.Equal(prices, again);
        Assert.All(prices, p => Assert.InRange(p, (int)Math.Ceiling(asked.Price * (1 - most)), asked.Price));
        Assert.True(prices.Min() < asked.Price);
        Assert.Equal((asked.Price, "doi", false), (Ware(sim, asked.Id).Price, Ware(sim, asked.Id).Mood, Ware(sim, asked.Id).CanHaggle));
        SleepTo(sim, 4);
        Visit(sim, "ong_be");
        Assert.All(sim.StallHere()!.Wares, w => Assert.True(w.CanHaggle && w.Mood == null));
    }

    [Fact]
    public void Pretending_to_leave_works_once_and_never_below_the_floor()
    {
        Simulation sim = New();
        Stall stall = Visit(sim, "ong_be");
        Ware asked = stall.Wares.First();
        sim.Execute(new Haggle(asked.Id));
        int before = Ware(sim, asked.Id).Price;
        Assert.Equal(Result.OK, sim.Execute(new WalkAway(asked.Id)));
        Assert.InRange(Ware(sim, asked.Id).Price, (int)Math.Ceiling(asked.Price * 0.88), before);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new WalkAway(asked.Id)));
    }

    [Fact]
    public void Scarce_goods_sell_from_the_store_up_to_the_cap_and_never_loop_with_the_boat()
    {
        Assert.All(Town.HangHiem.Mon.Values.SelectMany(i => i), item =>
            Assert.True(!Data.Thuyen.Ban.TryGetValue(item, out int boat) || Math.Ceiling(Data.Thuyen.ThuMua[item] * Town.HangHiem.Gap) <= boat, item));
        Simulation sim = New();
        Visit(sim, "ba_xuyen");
        SleepTo(sim, 3);
        Want want = Visit(sim, "ba_xuyen").Wants.First();
        Fill(sim, want.Item, 20);
        int money = sim.State.Xu, store = Store(sim, want.Item);
        Assert.Equal(Result.OK, sim.Execute(new SellWare(want.Item, want.Amount)));
        Assert.Equal((money + want.Price * want.Amount, store - want.Amount), (sim.State.Xu, Store(sim, want.Item)));
        // Hết phần giá cao thì lái buôn vẫn mua, theo giá thường.
        Assert.Equal(Data.Thuyen.ThuMua[want.Item], sim.StallHere()!.Wants.Single(w => w.Item == want.Item).Price);
    }

    [Fact]
    public void Bought_things_forging_dye_and_coat_survive_a_save()
    {
        Simulation sim = New();
        Visit(sim, "ong_be");
        Assert.Equal(Result.OK, sim.Execute(new BuyWare("ren:riu")));
        Visit(sim, "co_thoa");
        Assert.Equal(Result.OK, sim.Execute(new BuyWare("may:ao_bong")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyWare("may:ao_bong")));
        Assert.Equal(Result.OK, sim.Execute(new BuyWare("nhuom:tim")));
        SleepTo(sim, 3);
        Ware thing = Visit(sim, "ba_xuyen").Wares.First(w => w.Kind == "hang_la");
        Assert.Equal(Result.OK, sim.Execute(new BuyWare(thing.Id)));
        SleepTo(sim, 4);

        GameState saved = RoundTrip(sim);
        StateCheck.Run(Data, saved);
        Assert.Equal(1, saved.NguoiChoi.Ren!.Single(r => r.Mon == "riu").So);
        Assert.Contains("ao_bong", saved.CongCu);
        Assert.Equal("tim", saved.NhanVat.MauAo);
        Assert.Contains(saved.Vung.First(v => v.VungId == "nha_minh").CongTrinh, c => c.Loai == thing.Key);
        Assert.Empty(saved.Pho!.HangCho);
    }

    [Fact]
    public void Three_bowls_teach_the_recipe()
    {
        Simulation sim = New();
        for (int day = 1; day <= 3; day++)
        {
            SleepTo(sim, day);
            Assert.DoesNotContain("bun_rieu", sim.State.NguoiChoi.DaHoc ?? []);
            Visit(sim, "ba_rieu");
            sim.State.NguoiChoi.Bung = 0;
            Assert.Equal(Result.OK, sim.Execute(new BuyWare("an:bun_rieu")));
        }
        Assert.Equal<IEnumerable<string>>(["bun_rieu"], sim.State.NguoiChoi.DaHoc!);
    }

    [Fact]
    public void The_stall_with_no_seller_opens_on_market_days_and_runs_out()
    {
        Simulation sim = New();
        sim.PutPlayer("lang_chinh", Town.Vung, Town.Sap.O with { Y = Town.Sap.O.Y + 1 });
        Assert.DoesNotContain(sim.Town!.People, p => p.Id == "sap_vang");
        SleepTo(sim, 3);
        Visit(sim, "sap_vang");
        int honey = Town.Sap.Mon["mat_ong"].So, store = Store(sim, "mat_ong");
        for (int i = 0; i < honey; i++) Assert.Equal(Result.OK, sim.Execute(new BuyWare("sap_vang:mat_ong")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyWare("sap_vang:mat_ong")));
        Assert.Equal(store + honey, Store(sim, "mat_ong"));
    }

    [Fact]
    public void A_save_from_before_the_town_opens()
    {
        Simulation sim = New();
        var old = System.Text.Json.Nodes.JsonNode.Parse(GameStateJson.ToJson(sim.State))!.AsObject();
        old["phien_ban"] = 21;
        old.Remove("pho");
        ((System.Text.Json.Nodes.JsonArray)old["vung"]!).Remove(((System.Text.Json.Nodes.JsonArray)old["vung"]!).First(v => (string)v!["vung_id"]! == Town.Vung));
        Simulation opened = new(Data, GameStateJson.FromJson(old.ToJsonString()));
        Assert.Contains(opened.State.Vung, v => v.VungId == Town.Vung);
        Assert.NotNull(opened.State.Pho);
    }

    [Fact]
    public void The_empty_stall_leaves_one_more_sign_after_each_part_of_its_story()
    {
        Simulation sim = New();
        Visit(sim, "ba_xuyen");
        string[] Keys()
        {
            sim.Wait(Data.CanBang.BuocMoiPhutGame);
            return [.. sim.Signs.Select(s => s.Key)];
        }
        Assert.Equal(["sap_vang"], Keys());
        for (int part = 1; part <= Data.MachChuyen["sap_vang"].Ky.Count; part++)
        {
            sim.State.ChuyenDaNgheList.RemoveAll(h => h.Mach == "sap_vang");
            sim.State.ChuyenDaNgheList.Add(new DaNgheChuyen(sim.State.LangId, "sap_vang", part, sim.State.Ngay));
            Assert.Equal(Math.Min(part + 1, 4), Keys().Length);
        }
        Assert.Contains("sap_vang_loi", Keys());
        Assert.All(sim.Signs, s => Assert.True(sim.Map.IsWalkable(s.Tile) && s.Explained));
    }
}
