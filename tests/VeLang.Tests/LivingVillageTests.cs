using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Làng tự sống, mục 6 của MILESTONE_6_PLAN.md, trên đúng bản đồ và dữ liệu người chơi gặp.</summary>
public class LivingVillageTests
{
    private static readonly GameData Data = GameData.Load(RealData.TogetherFiles());
    private static readonly string[] Campers = ["chi_sen", "co_nep", "cu_ti", "ong_chai", "thay_khue"];

    private static Simulation New() => Simulation.NewGame(Data);

    /// <summary>Đứng yên hết ngày rồi ngủ, gom mọi sự kiện.</summary>
    private static List<(int Step, IGameEvent What)> IdleDay(Simulation sim)
    {
        List<(int, IGameEvent)> seen = [.. sim.DrainEvents().Select(e => (sim.State.BuocTrongNgay, e))];
        while (sim.State.BuocTrongNgay < Data.CanBang.BuocMoiNgay)
        {
            sim.Wait(600);
            seen.AddRange(sim.DrainEvents().Select(e => (sim.State.BuocTrongNgay, e)));
        }
        sim.Execute(new Sleep());
        seen.AddRange(sim.DrainEvents().Select(e => (sim.State.BuocTrongNgay, e)));
        return seen;
    }

    private static void StandAt(Simulation sim, TrangThaiVung region, Tile t)
    {
        sim.PutPlayer(region.LangId, region.VungId, t);
        sim.State.NguoiChoi.Huong = Huong.Len;
    }

    private static TrangThaiVung Village(Simulation sim) => sim.State.Vung.First(v => v.VungId == "lang_cu");

    private static int Basket(Simulation sim, string person, string item) => sim.State.LangSong!.Gio.FirstOrDefault(g => g.Nguoi == person && g.Mon == item)?.So ?? 0;

    /// <summary>Ô giỏ của một người, tìm bằng cách đứng thử quanh chỗ họ.</summary>
    private static Tile BasketTile(Simulation sim, string person)
    {
        TrangThaiVung village = Village(sim);
        if (Data.BanDo[village.BanDo].Leu.FirstOrDefault(l => l.Nguoi.Contains(person)) is { } hut && sim.State.LangSong!.Tro.Any(t => t.Loai == person))
            return new Tile(hut.O.X + 2, hut.O.Y + 2);
        TrangThaiDanLang v = village.DanLang.First(d => d.Loai == person);
        TrangThaiCongTrinh house = village.CongTrinh.First(c => c.Id == v.Nha);
        Tile door = Data.CongTrinh[house.Loai].DoorAt(house.O);
        return door with { X = door.X + 1 };
    }

    [Fact]
    public void Three_households_live_by_the_lake_with_filled_baskets()
    {
        Simulation sim = New();
        Assert.Equal(Campers, sim.State.LangSong!.Tro.Select(t => t.Loai).Order());
        sim.PutPlayer(Village(sim).LangId, "lang_cu", Data.BanDo[Village(sim).BanDo].LoiVao);
        foreach (LeuCoSan hut in Data.BanDo[Village(sim).BanDo].Leu)
        {
            Assert.All(new TileSize(3, 2).TilesFrom(hut.O), t => Assert.False(sim.Map.IsWalkable(t)));
            Assert.All(new TileSize(3, 1).TilesFrom(hut.O with { Y = hut.O.Y + 2 }), t => Assert.True(sim.Map.IsWalkable(t)));
        }
        Assert.Equal((4, 4, 4, 3), (Basket(sim, "ba_to", "che"), Basket(sim, "ong_chai", "ca_ro"), Basket(sim, "co_nep", "com_trang"), Basket(sim, "chi_sen", "gach")));
    }

    [Fact]
    public void Idle_days_go_by_with_errands_and_a_story_every_day()
    {
        Simulation sim = New();
        Dictionary<string, int> expected = Data.Mon.Keys.ToDictionary(i => i, i => sim.State.Total(i));
        sim.DrainEvents();
        HashSet<string> stories = [];
        for (int day = 1; day <= 6; day++)
        {
            List<(int Step, IGameEvent What)> seen = IdleDay(sim);
            BasketTaken[] taken = [.. seen.Select(e => e.What).OfType<BasketTaken>()];
            Assert.Contains(taken, t => Campers.Contains(t.TakerId));
            // Đi tới nơi thật, không phải đợi tới hạn mới được tính.
            Assert.Contains(seen, e => e.What is BasketTaken t && Data.CanBang.TimeAt(e.Step).Minutes < Data.DanLang[t.TakerId].GioHang!.GioLay!.Value.Minutes + Data.CanBang.LangSong!.ChoLayPhut);
            // Người sang lấy hàng rải cả ngày, sáng chiều đều có.
            ClockTime[] hours = [.. seen.Where(e => e.What is BasketTaken).Select(e => Data.CanBang.TimeAt(e.Step))];
            Assert.Contains(hours, h => h.Minutes < 12 * 60);
            Assert.Contains(hours, h => h.Minutes >= 14 * 60);
            foreach (var (_, what) in seen)
            {
                if (what is BasketStocked put) expected[put.ItemId] += put.Amount;
                if (what is BasketTaken took) expected[took.ItemId] -= took.Amount;
            }
            foreach (string item in Data.Mon.Keys) Assert.True(expected[item] == sim.State.Total(item), $"ngày {day}, {item}: phải {expected[item]}, có {sim.State.Total(item)}");
            if (day >= 1) stories.Add(sim.State.LangSong!.Chuyen!.Id);
            foreach (HangGio g in sim.State.LangSong!.Gio)
                Assert.True(g.So <= Data.DanLang[g.Nguoi].GioHang!.Ra.GetValueOrDefault(g.Mon) + Data.DanLang[g.Nguoi].GioHang!.Them.GetValueOrDefault(g.Mon));
        }
        Assert.True(stories.Count >= 3, string.Join(", ", stories));
    }

    [Fact]
    public void A_better_rod_is_bought_from_Mr_Chai_and_mended_by_him_or_with_bamboo()
    {
        Simulation sim = New();
        sim.State.CongCuList.Add("can_cau");
        sim.State.Xu = 100;
        StandAt(sim, Village(sim), BasketTile(sim, "ong_chai"));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new BuyRod("can_truc")));      // chưa đủ bốn loài
        sim.State.SoCaList.AddRange(new[] { "ca_ro", "ca_diec", "tom", "ca_bong" }.Select(f => new DaCau(f, 1, 10, false)));
        Assert.Equal(Result.THIEU_XU, sim.Check(new BuyRod("can_truc")));
        sim.State.Xu = 200;
        Assert.Equal(Result.OK, sim.Execute(new BuyRod("can_truc")));
        Assert.Equal(50, sim.State.Xu);
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new BuyRod("can_truc")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new RepairRod("can_truc", WithGoods: false)));   // chưa mòn

        sim.State.CanMonList.Add(new CanMon("can_truc", 75));
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Check(new RepairRod("can_truc", WithGoods: true)));
        Assert.Equal(Result.OK, sim.Execute(new RepairRod("can_truc", WithGoods: false)));
        Assert.Equal(40, sim.State.Xu);
        Assert.Null(sim.State.CanMon);

        sim.State.CanMonList.Add(new CanMon("can_truc", 150));
        StandAt(sim, Village(sim), new Tile(1, 1));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new RepairRod("can_truc", WithGoods: false)));   // đứng xa ông
    }

    [Fact]
    public void Basket_goods_are_bought_with_coins_and_the_needed_thing_is_bought_back()
    {
        Simulation sim = New();
        sim.State.Xu = 20;
        StandAt(sim, Village(sim), BasketTile(sim, "ong_chai"));
        Assert.Equal("mua_ban", sim.PeekInteract()?.ActionId);
        Assert.Equal("ong_chai", sim.ShopHere()!.Person);
        Assert.Equal(Result.OK, sim.Execute(new BuyItem("ca_ro", 2)));
        Assert.Equal((14, 2, 2), (sim.State.Xu, Basket(sim, "ong_chai", "ca_ro"), sim.InStock("ca_ro")));
        Assert.NotEqual(Result.OK, sim.Check(new BuyItem("ca_ro", 3)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new SellGoods("com_trang", 1)));   // chưa có cơm trong kho

        StandAt(sim, Village(sim), BasketTile(sim, "ba_to"));
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("ca_ro", 1)));
        Assert.Equal((16, 1), (sim.State.Xu, sim.InStock("ca_ro")));
        Assert.Contains("ba_to", sim.State.LangSong!.CoDu);
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new SellGoods("ca_ro", 1)));
        sim.Execute(new Sleep());
        Assert.Equal(6, Basket(sim, "ba_to", "che"));
    }

    [Fact]
    public void Selling_what_a_basket_sells_never_pays_more_than_it_cost()
    {
        int busy = Data.CongTrinh.Values.Where(c => c.PhienCho != null).Select(c => 1).FirstOrDefault();
        Dictionary<string, int> best = new(Data.Thuyen.ThuMua);
        foreach (PhienCho market in Data.CongTrinh.Values.Select(c => c.PhienCho).OfType<PhienCho>())
            foreach ((string item, int price) in market.ThuMua.Concat(Data.Thuyen.ThuMua))
                best[item] = Math.Max(best.GetValueOrDefault(item), (int)Math.Ceiling(price * market.GiaHon));
        Assert.True(busy == 1);
        GioHang[] baskets = [.. Data.DanLang.Values.Select(d => d.GioHang).OfType<GioHang>()];
        foreach ((string item, int price) in baskets.SelectMany(b => b.Ban))
        {
            Assert.True(price > best.GetValueOrDefault(item), $"{item}: giỏ bán {price}, thuyền hay chợ trả {best.GetValueOrDefault(item)}");
            Assert.All(baskets.Where(b => b.Tra.ContainsKey(item)), b => Assert.True(b.Tra[item] < price, item));
        }
        // Thứ nào người này cần thì có người khác làm ra, đủ cho cả làng mà vẫn còn phần cho người chơi.
        foreach (string item in baskets.SelectMany(b => b.Can.Keys).Distinct())
            Assert.True(baskets.Sum(b => b.Ra.GetValueOrDefault(item)) > baskets.Sum(b => b.Can.GetValueOrDefault(item)), item);
    }

    [Fact]
    public void A_shift_counts_real_work_and_pays_a_tag_that_brings_help()
    {
        Simulation sim = New();
        TrangThaiVung village = Village(sim);
        // Ở ô cửa nhà bà thì phím E là ngủ nhờ, nên đợi bà ra quán đã.
        sim.Wait(Data.CanBang.BuocMoiPhutGame * 60);
        TrangThaiDanLang to = village.DanLang.First(v => v.Loai == "ba_to");
        StandAt(sim, village, to.O);
        Assert.Equal("noi_chuyen", sim.PeekInteract()?.ActionId);
        Assert.True(sim.TalkHere()!.Shift!.CanAccept);
        Assert.Equal(Result.OK, sim.Execute(new AcceptShift()));

        foreach (int turn in new[] { 0, 1 })
        {
            (TrangThaiVung region, Tile herb) = FindResource(sim, "hai_rau", turn);
            StandAt(sim, region, herb);
            Assert.Equal("hai_rau", sim.PressE());
        }
        Assert.Contains(sim.DrainEvents(), e => e is ShiftDone("ba_to"));
        Assert.Equal(4, Skills.Count(sim.State.NguoiChoi, "rung"));   // vừa làm vừa học thì tính gấp đôi
        Assert.Equal(1, sim.State.LangSong!.The.Single().So);
        Assert.Contains("ba_to", sim.State.LangSong.DaGiup);

        StandAt(sim, village, village.DanLang.First(v => v.Loai == "ba_to").O);
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new AcceptShift()));
        Assert.Equal(Result.OK, sim.Execute(new SpendTag()));
        Assert.Empty(sim.State.LangSong.The);
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new SpendTag()));
        sim.Execute(new Sleep());
        Assert.Contains(sim.DrainEvents(), e => e is GoodsCarried("ba_to", _));
        Assert.Empty(sim.State.LangSong.Hen);
    }

    private static (TrangThaiVung, Tile) FindResource(Simulation sim, string action, int skip)
    {
        foreach (TrangThaiVung region in sim.State.Vung)
        {
            sim.PutPlayer(region.LangId, region.VungId, Data.BanDo[region.BanDo].LoiVao);
            for (int y = 0; y < sim.Map.Rows; y++)
                for (int x = 0; x < sim.Map.Cols; x++)
                    if (sim.Map.ResourceAt(new Tile(x, y))?.Viec == action && sim.Map.IsWalkable(new Tile(x, y)) && skip-- == 0) return (region, new Tile(x, y));
        }
        throw new InvalidOperationException(action);
    }

    [Fact]
    public void A_builders_tag_raises_the_site_one_more_night()
    {
        Simulation sim = New();
        TrangThaiVung village = Village(sim);
        CongTrinh slow = Data.CongTrinh.Values.First(c => c.SoDem >= 3 && c.Nguoi == null && c.Kho != null);
        TrangThaiCongTrinh site = new(sim.State.IdKe++, slow.Id, new Tile(60, 2), 0, new Dictionary<string, int>());
        ((List<TrangThaiCongTrinh>)village.CongTrinh).Add(site);
        sim.State.LangSong!.HenList.Add("chu_kha");
        sim.Execute(new Sleep());
        Assert.Equal(2, site.DemDaQua);
        Assert.Empty(sim.State.LangSong.Hen);
    }

    [Fact]
    public void Practice_makes_the_work_quicker()
    {
        Simulation sim = New();
        Assert.Equal(1, Skills.Factor(Data, sim.State.NguoiChoi, "chat_cay"));
        sim.State.NguoiChoi.TayNgheList.Add(new SoHang("moc", 100));
        Assert.Equal(1 - 2 * 0.1667, Skills.Factor(Data, sim.State.NguoiChoi, "chat_cay"), 4);
        Assert.Equal(1, Skills.Factor(Data, sim.State.NguoiChoi, "tuoi"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_story_is_told_differently_to_those_who_were_there(bool present)
    {
        Simulation sim = New();
        sim.Execute(new Sleep());
        ChuyenNgay story = Data.ChuyenNgay[sim.State.LangSong!.Chuyen!.Id];
        TrangThaiVung village = Village(sim);
        Tile far = Data.BanDo[village.BanDo].LoiVao;
        sim.PutPlayer(village.LangId, village.VungId, present ? BasketTile(sim, story.Cho) : far);
        while (Data.CanBang.TimeAt(sim.State.BuocTrongNgay) < story.Den) sim.Wait(100);
        Assert.Equal(present, sim.State.LangSong.Chuyen!.CoMat);
        while (Data.CanBang.TimeAt(sim.State.BuocTrongNgay) < Data.CanBang.LangSong!.GioKe) sim.Wait(100);
        sim.DrainEvents();
        sim.PutPlayer(village.LangId, village.VungId, Data.BanDo[village.BanDo].DiemNghi);
        sim.Wait(1);
        HappeningTold told = Assert.Single(sim.DrainEvents().OfType<HappeningTold>());
        Assert.Equal((story.Id, present), (told.Id, told.Present));
    }

    [Fact]
    public void A_camper_moves_into_the_village_once_there_is_work_and_a_house()
    {
        Simulation sim = New();
        TrangThaiVung village = Village(sim);
        var buildings = (List<TrangThaiCongTrinh>)village.CongTrinh;
        sim.PutPlayer(village.LangId, village.VungId, Data.BanDo[village.BanDo].LoiVao);
        foreach (string kind in new[] { "bep_lang", "nha_tranh", "nha_tranh" })
        {
            Tile spot = new TileSize(40, 30).TilesFrom(new Tile(80, 2)).First(t => sim.Check(new PlaceBuilding("nha_tranh", t)) == Result.THIEU_VAT_LIEU
                && buildings.All(c => Math.Abs(c.O.X - t.X) > 6 || Math.Abs(c.O.Y - t.Y) > 5));
            buildings.Add(new TrangThaiCongTrinh(sim.State.IdKe++, kind, spot, Data.CongTrinh[kind].SoDem, null));
            sim.Map.Refresh();
        }
        sim.Execute(new Sleep());
        Assert.Contains(village.DanLang, v => v.Loai == "co_nep");
        Assert.DoesNotContain(sim.State.LangSong!.Tro, t => t.Loai == "co_nep");
        sim.PutPlayer(village.LangId, village.VungId, Data.BanDo[village.BanDo].LoiVao);
        Assert.Equal(sim.State.LangSong.Tro.Any(t => t.Loai == "cu_ti"), !sim.Map.IsWalkable(new Tile(54, 28)));
    }

    [Fact]
    public void A_saved_day_goes_on_the_same_and_an_old_save_gets_its_huts()
    {
        Simulation sim = New();
        sim.Wait(Data.CanBang.BuocMoiPhutGame * 60 * 6);
        Simulation copy = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.State)));
        sim.Wait(3000);
        copy.Wait(3000);
        sim.Execute(new Sleep());
        copy.Execute(new Sleep());
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(copy.State));

        var old = System.Text.Json.Nodes.JsonNode.Parse(GameStateJson.ToJson(sim.State))!.AsObject();
        old.Remove("lang_song");
        old["phien_ban"] = 19;
        GameState loaded = GameStateJson.FromJson(old.ToJsonString());
        StateCheck.Run(Data, loaded, fitToMap: true);
        Assert.Equal(Campers, new Simulation(Data, loaded).State.LangSong!.Tro.Select(t => t.Loai).Order());
    }
}
