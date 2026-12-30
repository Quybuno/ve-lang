using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Kinh tế cả game, đầu việc KT-T1 tới KT-T5 của KINH_TE.md, trên đúng dữ liệu người chơi gặp.</summary>
public class EconomyTests
{
    private static readonly GameData Data = GameData.Load(RealData.TogetherFiles());
    private static readonly PhoCho Town = Data.PhoCho!;
    private static readonly Thuyen Prices = Data.Thuyen;

    private static Simulation New()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.Xu = 2000;
        return sim;
    }

    private static TrangThaiVung Village(Simulation sim) => sim.State.Vung.First(v => v.VungId == "lang_cu");

    private static void Fill(Simulation sim, string item, int amount) => Village(sim).CongTrinh.First(c => c.TonKho != null && c.Chu == null).TonKho![item] = amount;

    private static void SleepTo(Simulation sim, int day)
    {
        while (sim.State.Ngay < day) sim.Execute(new Sleep());
    }

    private static void Morning(Simulation sim)
    {
        int noon = 3 * 60 * Data.CanBang.BuocMoiPhutGame;
        if (sim.State.BuocTrongNgay < noon) sim.Wait(noon - sim.State.BuocTrongNgay);
    }

    /// <summary>Đứng ngay dưới một người ở phố, quay mặt vào họ.</summary>
    private static Stall Visit(Simulation sim, string person)
    {
        Tile at = Town.Nguoi.First(p => p.Id == person).O;
        sim.PutPlayer("lang_chinh", Town.Vung, at with { Y = at.Y + 1 });
        sim.State.NguoiChoi.Huong = Huong.Len;
        Morning(sim);
        return sim.StallHere()!;
    }

    private static Simulation AtTheBoat(int day = 4)
    {
        Simulation sim = New();
        SleepTo(sim, day);
        (string region, Tile pier) = sim.State.Vung.Where(v => Data.BanDo[v.BanDo].BenDo != null).Select(v => (v.VungId, Data.BanDo[v.BanDo].BenDo!.Value)).First();
        sim.PutPlayer("lang_chinh", region, pier);
        foreach (Huong facing in Enum.GetValues<Huong>())
        {
            sim.State.NguoiChoi.Huong = facing;
            if (sim.ShopHere() != null) break;
        }
        return sim;
    }

    /// <summary>Đứng ở cửa một chuồng đã dựng xong của làng.</summary>
    private static TrangThaiCongTrinh Coop(Simulation sim, string building)
    {
        TrangThaiVung village = Village(sim);
        TrangThaiCongTrinh? coop = village.CongTrinh.FirstOrDefault(c => c.Loai == building && c.Chu == null);
        if (coop == null)
        {
            // Chỗ trống đầu tiên đặt được, dựng luôn cho xong.
            CongTrinh def = Data.CongTrinh[building];
            BanDo map = Data.BanDo[village.BanDo];
            foreach (Tile origin in map.KichThuoc.TilesFrom(new Tile(0, 0)))
            {
                if (!def.FootprintAt(origin).Append(def.DoorAt(origin)).All(t => t.X < map.KichThuoc.Cols && t.Y < map.KichThuoc.Rows && map.Nen[t.Y][t.X] == '.'
                    && !village.CongTrinh.Any(c => Data.CongTrinh[c.Loai].FootprintAt(c.O).Append(Data.CongTrinh[c.Loai].AccessAt(c.O)).Contains(t)))) continue;
                coop = new TrangThaiCongTrinh(sim.State.IdKe++, building, origin, def.SoDem);
                village.CongTrinhList.Add(coop);
                break;
            }
        }
        sim.PutPlayer("lang_chinh", "lang_cu", Data.CongTrinh[building].DoorAt(coop!.O));
        sim.State.NguoiChoi.Huong = Huong.Len;
        return coop;
    }

    private static TrangThaiVatNuoi Add(Simulation sim, TrangThaiCongTrinh coop, string species, int? age = null, string? name = null)
    {
        TrangThaiVatNuoi animal = new(sim.State.IdKe++, species, coop.Id, daAn: false, ten: name, tuoi: age);
        Village(sim).VatNuoiList.Add(animal);
        return animal;
    }

    private static TrangThaiVatNuoi[] In(Simulation sim, TrangThaiCongTrinh coop) => [.. Village(sim).VatNuoi.Where(a => a.Chuong == coop.Id)];

    // ---- KT-T1 ----

    [Fact]
    public void Fish_have_the_new_prices_and_the_spring_pond_gives_no_big_fish()
    {
        Assert.Equal((4, 4, 4, 6, 6), (Prices.ThuMua["ca_tre"], Prices.ThuMua["ca_me"], Prices.ThuMua["ca_troi"], Prices.ThuMua["luon"], Prices.ThuMua["ca_ngao"]));
        Assert.Equal((12, 14, 15, 18, 20, 120), (Prices.ThuMua["ca_chep"], Prices.ThuMua["ca_qua"], Prices.ThuMua["tram_co"], Prices.ThuMua["ca_chien"], Prices.ThuMua["tram_den"], Prices.ThuMua["cu_tram"]));
        Assert.All(Data.CongTrinh["ao_ca"].MoiSang!["xuan"].Keys, fish => Assert.NotEqual("to", Data.Ca.First(f => f.Mon == fish).Co));
        Assert.All(Data.Ca.Where(f => f.Co == "to"), f => Assert.Equal((4, "ca_to", 1), (Prices.LimitOf(f.Mon), Prices.LimitKey(f.Mon), Prices.SellLotOf(f.Mon))));
    }

    [Fact]
    public void Past_the_limit_the_boat_pays_two_thirds_until_the_next_visit()
    {
        Simulation sim = AtTheBoat();
        Fill(sim, "trung", 100);
        int money = sim.State.Xu;
        Assert.Equal(12, sim.ShopHere()!.Han!["trung"]);
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("trung", 30)));
        Assert.Equal(money + 12 * 4 + 18 * 3, sim.State.Xu);
        Assert.Equal(0, sim.ShopHere()!.Han!["trung"]);

        // Bán làm nhiều lần cũng ra đúng chừng ấy xu.
        Simulation pieces = AtTheBoat();
        Fill(pieces, "trung", 100);
        foreach (int lot in (int[])[7, 7, 7, 7, 2]) Assert.Equal(Result.OK, pieces.Execute(new SellGoods("trung", lot)));
        Assert.Equal(sim.State.Xu, pieces.State.Xu);

        // Hạn đã dùng nằm trong bản lưu.
        Simulation loaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.State)));
        StateCheck.Run(Data, loaded.State);
        Assert.Equal(0, loaded.ShopHere()!.Han!["trung"]);

        Simulation next = AtTheBoat(day: 7);
        Fill(next, "trung", 10);
        Assert.Equal(12, next.ShopHere()!.Han!["trung"]);
    }

    [Fact]
    public void Big_fish_share_one_limit_of_four()
    {
        Simulation sim = AtTheBoat();
        Fill(sim, "ca_chep", 3);
        Fill(sim, "ca_qua", 3);
        int money = sim.State.Xu;
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("ca_chep", 3)));
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("ca_qua", 3)));
        Assert.Equal(money + 3 * 12 + 14 + 2 * Prices.ReducedPrice(14), sim.State.Xu);
    }

    // ---- KT-T2 ----

    [Fact]
    public void The_town_trader_buys_everything_only_on_market_days()
    {
        Simulation sim = New();
        Assert.DoesNotContain(Visit(sim, "ba_xuyen").Wants, w => w.Full != null);
        Assert.Null(sim.StallHere()!.Animals);
        SleepTo(sim, 3);
        Stall stall = Visit(sim, "ba_xuyen");
        Assert.All(Prices.ThuMua.Keys, item => Assert.Contains(stall.Wants, w => w.Item == item));
        Assert.Contains(stall.Wants, w => w.Item == "com_trang" && w.Price == 8);

        Want go = stall.Wants.First(w => w.Item == "go");
        Fill(sim, "go", 50);
        int money = sim.State.Xu;
        Assert.Equal(Result.OK, sim.Execute(new SellWare("go", 50)));
        Assert.Equal(money + 40 * go.Price + 10 * Prices.ReducedPrice(go.Price), sim.State.Xu);
    }

    [Fact]
    public void Scarce_goods_move_to_the_ordinary_price_after_their_own_limit()
    {
        Simulation sim = New();
        SleepTo(sim, 3);
        Want scarce = Visit(sim, "ba_xuyen").Wants.First(w => w.Full == null);
        Assert.Equal((int)Math.Ceiling(Prices.ThuMua[scarce.Item] * Town.HangHiem.Gap), scarce.Price);
        Fill(sim, scarce.Item, 30);
        Assert.Equal(Result.OK, sim.Execute(new SellWare(scarce.Item, 12)));
        Want after = sim.StallHere()!.Wants.Single(w => w.Item == scarce.Item);
        Assert.Equal((Prices.ThuMua[scarce.Item], Math.Min(Prices.LimitOf(scarce.Item), int.MaxValue)), (after.Price, after.Full));
    }

    [Fact]
    public void Nothing_that_is_sold_can_be_sold_back_for_more()
    {
        Dictionary<string, int> best = new(Prices.ThuMua);
        foreach (PhienCho market in Data.CongTrinh.Values.Select(c => c.PhienCho).OfType<PhienCho>())
            foreach ((string item, int price) in market.ThuMua.Concat(Prices.ThuMua))
                best[item] = Math.Max(best.GetValueOrDefault(item), (int)Math.Ceiling(price * market.GiaHon));
        foreach (string item in Town.HangHiem.Mon.Values.SelectMany(i => i))
            best[item] = Math.Max(best[item], (int)Math.Ceiling(Prices.ThuMua[item] * Town.HangHiem.Gap));
        foreach (NguoiPho p in Town.Nguoi)
            foreach ((string item, int price) in p.Tra ?? new Dictionary<string, int>())
                best[item] = Math.Max(best.GetValueOrDefault(item), price);
        GioHang[] baskets = [.. Data.DanLang.Values.Select(d => d.GioHang).OfType<GioHang>()];
        foreach (GioHang basket in baskets)
            foreach ((string item, int price) in basket.Tra)
                best[item] = Math.Max(best.GetValueOrDefault(item), price);

        IEnumerable<(string Item, int Price)> asked =
        [
            .. Prices.Ban.Select(g => (g.Key, g.Value)),
            .. Data.CongTrinh.Values.SelectMany(c => c.PhienCho?.Ban ?? new Dictionary<string, int>()).Select(g => (g.Key, g.Value)),
            .. Town.Giong!.Select(g => (g.Key, g.Value.Gia)),
            .. Town.Sap.Mon.Select(g => (g.Key, g.Value.Gia)),
            .. baskets.SelectMany(b => b.Ban).Select(g => (g.Key, g.Value)),
        ];
        Assert.All(asked, a => Assert.True(a.Price >= best.GetValueOrDefault(a.Item), $"{a.Item}: bán ra {a.Price}, thu vào {best.GetValueOrDefault(a.Item)}"));
    }

    // ---- KT-T3 ----

    [Fact]
    public void Animals_grow_only_on_days_they_eat_and_the_young_need_nothing()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_ga");
        Village(sim).VatNuoiList.RemoveAll(a => a.Chuong == coop.Id);
        TrangThaiVatNuoi chick = Add(sim, coop, "ga", age: 0), hen = Add(sim, coop, "ga", age: 6);
        for (int night = 0; night < 3; night++) sim.Execute(new Sleep());
        Assert.Equal((3, 6), (chick.Tuoi, hen.Tuoi));
        sim.Execute(new Sleep());
        Assert.Equal(3, chick.Tuoi);
        Assert.DoesNotContain(Village(sim).Dong, d => d.Mon == "trung");
    }

    [Fact]
    public void One_corn_feeds_two_hens()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_ga");
        Village(sim).VatNuoiList.RemoveAll(a => a.Chuong == coop.Id);
        for (int i = 0; i < 3; i++) Add(sim, coop, "ga");
        Fill(sim, "ngo", 10);
        int before = sim.State.Total("ngo");
        Assert.Equal(RuleIds.ChoAn, sim.PressE());
        Assert.Equal(before - 2, sim.State.Total("ngo"));
        Assert.All(In(sim, coop), a => Assert.True(a.DaAn));
    }

    [Fact]
    public void Eggs_hatch_after_three_nights_and_wait_when_the_coop_is_full()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_ga");
        Village(sim).VatNuoiList.RemoveAll(a => a.Chuong == coop.Id);
        for (int i = 0; i < 5; i++) Add(sim, coop, "ga");
        Fill(sim, "trung", 4);
        Fill(sim, "ngo", 10);
        Assert.Equal(RuleIds.ChoAn, sim.PressE());   // gà đói thì E cho ăn trước, rồi mới mở bảng chuồng
        Assert.Equal(RuleIds.XemChuong, sim.PeekInteract()?.ActionId);
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));
        Assert.Equal(Result.OK, sim.Execute(new SetBrood("ga")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SetBrood("ga")));
        for (int night = 0; night < 2; night++) sim.Execute(new Sleep());
        Assert.Equal(5, In(sim, coop).Length);
        sim.Execute(new Sleep());
        Assert.Equal(6, In(sim, coop).Length);   // còn một chỗ thì nở một con
        Assert.Equal(2, Village(sim).Ap!.Single().So);

        GameState saved = GameStateJson.FromJson(GameStateJson.ToJson(sim.State));
        StateCheck.Run(Data, saved);
        Assert.Equal(2, saved.Vung.First(v => v.VungId == "lang_cu").Ap!.Single().So);

        Coop(sim, "chuong_ga");
        Village(sim).DongList.Clear();   // trứng nằm ở cửa thì E nhặt trước
        Assert.Equal(RuleIds.ChoAn, sim.PressE());
        Assert.Equal(Result.OK, sim.Execute(new WidenCoop()));
        Assert.Equal((2000 - 90, Result.KHONG_CO_GI), (sim.State.Xu, sim.Execute(new WidenCoop())));
        sim.Execute(new Sleep());
        Assert.Equal(8, In(sim, coop).Length);
        Assert.Null(Village(sim).Ap);
    }

    [Fact]
    public void A_sow_that_ate_for_seven_days_has_three_piglets()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_heo");
        TrangThaiVatNuoi sow = Add(sim, coop, "heo");
        for (int day = 1; day <= 7; day++)
        {
            sow.DaAn = true;
            sim.Execute(new Sleep());
            Assert.Equal(day < 7 ? 1 : 4, In(sim, coop).Length);
        }
    }

    [Fact]
    public void Two_buffaloes_that_ate_for_ten_days_have_one_calf()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_trau");
        coop.Noi = true;
        TrangThaiVatNuoi[] pair = [Add(sim, coop, "trau"), Add(sim, coop, "trau")];
        for (int day = 1; day <= 10; day++)
        {
            foreach (TrangThaiVatNuoi a in pair) a.DaAn = true;
            sim.Execute(new Sleep());
        }
        Assert.Equal(3, In(sim, coop).Length);
    }

    [Fact]
    public void A_bought_animal_sold_at_once_is_a_loss()
    {
        foreach ((string animal, int cost) in Prices.BanVatNuoi)
        {
            VatNuoi def = Data.VatNuoi[animal];
            Assert.True(def.LivePrice(def.TuoiGiong) < cost, animal);
            Assert.True(def.MeatPrice(def.TuoiGiong) is not { } meat || meat < cost, animal);
        }
    }

    [Fact]
    public void Sold_animals_leave_the_next_morning_and_named_ones_are_asked_about()
    {
        Simulation sim = New();
        TrangThaiCongTrinh coop = Coop(sim, "chuong_ga");
        Village(sim).VatNuoiList.RemoveAll(a => a.Chuong == coop.Id);
        TrangThaiVatNuoi named = Add(sim, coop, "ga", age: 10, name: "Mơ"), young = Add(sim, coop, "ga", age: 1);
        TrangThaiVatNuoi[] hens = [Add(sim, coop, "ga"), Add(sim, coop, "ga")];
        SleepTo(sim, 3);
        Stall stall = Visit(sim, "ba_xuyen");
        Assert.DoesNotContain(stall.Animals!, a => a.Id == young.Id);
        int money = sim.State.Xu;
        Assert.Equal(Result.CON_CO_TEN, sim.Execute(new SellAnimal(named.Id, Meat: true)));
        Assert.Equal(Result.OK, sim.Execute(new SellAnimal(named.Id, Meat: true, Confirmed: true)));
        Assert.Equal(Result.OK, sim.Execute(new SellAnimal(hens[0].Id, Meat: false)));
        Assert.Equal(money + 46 + 34, sim.State.Xu);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellAnimal(hens[0].Id, Meat: false)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new SellAnimal(hens[1].Id, Meat: true)));   // chưa đủ ngày
        Assert.Equal(0, sim.StallHere()!.Animals!.Single(a => a.Id == hens[1].Id).LiveLeft);
        Assert.Equal(4, In(sim, coop).Length);
        sim.Execute(new Sleep());
        Assert.Equal([young.Id, hens[1].Id], In(sim, coop).Select(a => a.Id));
    }

    [Fact]
    public void Animals_of_an_older_save_count_as_grown()
    {
        Simulation sim = New();
        var old = System.Text.Json.Nodes.JsonNode.Parse(GameStateJson.ToJson(sim.State))!.AsObject();
        old["phien_ban"] = 23;
        Simulation opened = new(Data, GameStateJson.FromJson(old.ToJsonString()));
        Assert.All(opened.State.Vung.SelectMany(v => v.VatNuoi), a => Assert.Null(a.Tuoi));
        Assert.NotNull(Data.VatNuoi["ga"].LivePrice(Data.VatNuoi["ga"].TuoiGiong));
    }

    // ---- KT-T5 ----

    [Fact]
    public void Sticky_rice_seedlings_are_twelve_a_market_day()
    {
        Simulation sim = New();
        Assert.DoesNotContain(Visit(sim, "ba_xuyen").Wares, w => w.Key == "ma_nep");
        SleepTo(sim, 3);
        Assert.Equal(12, Visit(sim, "ba_xuyen").Wares.Single(w => w.Key == "ma_nep").Left);
        for (int i = 0; i < 12; i++) Assert.Equal(Result.OK, sim.Execute(new BuyWare("hat:ma_nep")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new BuyWare("hat:ma_nep")));
        Assert.Equal((8, 5), (Prices.ThuMua["thoc_nep"], Prices.ThuMua["thoc"]));
    }

    [Fact]
    public void The_horn_bow_is_made_for_whoever_owns_a_bow_and_is_mended_for_coins()
    {
        Simulation sim = New();
        Assert.DoesNotContain(Visit(sim, "ong_be").Wares, w => w.Kind == RuleIds.BanCung);
        sim.State.CongCuList.Add("cung");
        Assert.Equal(Result.OK, sim.Execute(new BuyWare("cung:cung_sung")));
        Assert.Equal(2000 - 220, sim.State.Xu);
        Assert.Equal([7, 9], sim.Bows.Select(b => b.Bow.Tam));
        RodSystem.SetWear(sim.State, "cung_sung", 200);
        RodSystem.SetWear(sim.State, "cung", 80);
        int money = sim.State.Xu;
        Assert.Equal(Result.OK, sim.Execute(new BuyWare("sua_cung:cung_sung")));
        Assert.Equal(money - 25, sim.State.Xu);
        Fill(sim, "tre", 5);
        Assert.Equal(Result.OK, sim.Execute(new RepairRod("cung", WithGoods: true)));
        Assert.Equal((200, 80), (sim.Bows.Single(b => b.ToolId == "cung_sung").Left, sim.Bows.Single(b => b.ToolId == "cung").Left));
    }
}
