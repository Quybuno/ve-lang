using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>
/// Dân làng chở hàng về kho. Kho ở (17, 7), cửa (18, 10), tâm nền (19, 8.5), tầm 12 ô, sẵn 5 ngô.
/// Chú Kha đang rảnh ở cửa kho lúc 06:00, mỗi ô mất 24 bước.
/// </summary>
public class HaulTests
{
    private static readonly GameData Data = GameData.Load(TestWorld.Files());
    private static readonly Tile StorageDoor = new(18, 10);

    [Fact]
    public void One_trip_picks_up_and_delivers()
    {
        Simulation sim = WithKha();
        AddPile(sim, 20, 12, "go", 14);
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.Wait(29);
        Assert.Null(kha.Viec); // chỉ tìm việc ở bước chia hết cho 30
        sim.Wait(1);
        Assert.Equal(new ViecCho(100, "go", 10, 2, TrangThaiViec.DiLay), kha.Viec);
        Assert.Equal((StorageDoor, new Tile(19, 10), 1), (kha.O, kha.OToi, kha.BuocDi));

        sim.DrainEvents();
        sim.Wait(4 * 24 - 1); // bốn ô, đứng ngay trên đống hàng
        Assert.Equal((new Tile(20, 12), TrangThaiViec.DiLay), (kha.O, kha.Viec!.TrangThai));
        sim.Wait(1);
        Assert.Equal(new ViecCho(100, "go", 10, 2, TrangThaiViec.DangGanh), kha.Viec);
        Assert.Equal(4, sim.State.Dong[0].So);
        Assert.Equal([new PileChanged(100), new HaulPicked("chu_kha", "go", 10)], sim.DrainEvents());

        sim.Wait(4 * 24);
        Assert.Equal((StorageDoor, 10), (kha.O, sim.State.CongTrinh[1].Ton!["go"]));
        Assert.Equal([new StorageChanged(2, "go", 10), new HaulDelivered("chu_kha", "go", 10)], sim.DrainEvents());
    }

    [Fact]
    public void Everything_in_range_is_home_by_evening_and_the_rest_stays()
    {
        Simulation sim = WithKha();
        AddPile(sim, 6, 8, "rom", 25);   // mép xa nhất của tầm kho: đúng 12 ô
        AddPile(sim, 5, 8, "rom", 25);   // quá tầm một ô
        AddPile(sim, 31, 8, "trung", 1); // gốc đa chắn, tâm thì gần nhưng phải còn đường tới
        AddPile(sim, 14, 15, "ngo", 33);
        AddPile(sim, 13, 4, "go", 40);
        AddPile(sim, 27, 16, "rom", 6);
        AddPile(sim, 18, 22, "go", 7);   // ngoài tầm
        sim.Execute(new Sleep());

        Assert.Equal([(new Tile(5, 8), 25), (new Tile(31, 8), 1), (new Tile(18, 22), 7)], sim.State.Dong.Select(d => (d.O, d.So)));
        IReadOnlyDictionary<string, int> stock = sim.State.CongTrinh[1].Ton!;
        Assert.Equal((40, 31, 38), (stock["go"], stock["rom"], stock["ngo"]));
        Assert.Null(sim.State.DanLang[0].Viec);
    }

    /// <summary>Đống mà dân sẽ không bao giờ gánh thì phải nói cho người chơi biết. Kho đầy là chuyện khác, vơi rồi dân lại gánh.</summary>
    [Theory]
    [InlineData(5, 8, "rom", true, 5, true)]
    [InlineData(6, 8, "rom", true, 5, false)]
    [InlineData(6, 8, "rom", true, 500, false)]
    [InlineData(5, 8, "rom", false, 5, false)]        // chưa có ai gánh hàng
    [InlineData(5, 8, "hat_ngo", true, 5, false)]     // đồ bỏ túi, kho không nhận
    public void Pile_nobody_will_carry_is_told_apart(int x, int y, string item, bool withKha, int inStock, bool tooFar)
    {
        Simulation sim = WithKha();
        if (!withKha) sim.State.DanLangList.Clear();
        sim.State.CongTrinh[1].TonKho!["ngo"] = inStock;
        AddPile(sim, x, y, item, 25);
        Assert.Equal(tooFar, sim.IsTooFarToHaul(new Tile(x, y)));
        Assert.False(sim.IsTooFarToHaul(new Tile(x, y + 1)));
    }

    /// <summary>Hàng khô tự tìm kho thóc, để kho nhỏ còn chỗ cho gỗ đá. Kho thóc đầy hoặc ở xa thì về kho nhỏ như cũ.</summary>
    [Theory]
    [InlineData("rom", 100, 12, 50)]
    [InlineData("go", 100, 12, 2)]
    [InlineData("rom", 0, 12, 2)]
    [InlineData("rom", 100, 1, 2)]
    public void Goods_prefer_the_storage_made_for_them(string item, int room, int range, int expected)
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/cong_trinh/kho_thoc.json"] = files["data/cong_trinh/kho_moc1.json"].Replace("kho_moc1", "kho_thoc")
            .Replace("[\"do_kho\", \"do_tuoi\", \"vat_lieu\"]", "[\"do_kho\"]").Replace("\"tam\": 12", $"\"tam\": {range}");
        Simulation sim = WithKha(GameData.Load(files));
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(50, "kho_thoc", new Tile(20, 18), 0, new Dictionary<string, int> { ["ngo"] = 500 - room }));
        sim.Map.Refresh();
        AddPile(sim, 19, 12, item, 6);
        sim.Wait(30);
        Assert.Equal(expected, sim.State.DanLang[0].Viec!.Kho);
    }

    [Fact]
    public void Nearest_pile_by_walking_comes_first_then_the_lower_id()
    {
        Simulation sim = WithKha();
        AddPile(sim, 18, 6, "go", 1);  // sát sau kho nhưng phải đi vòng
        AddPile(sim, 20, 12, "go", 1); // hai đống cách cửa kho bốn ô
        AddPile(sim, 16, 12, "go", 1);
        List<int> order = [];
        for (int i = 0; i < 2000; i++)
        {
            sim.Step(default);
            if (sim.State.DanLang[0].Viec is { } job && (order.Count == 0 || order[^1] != job.Dong)) order.Add(job.Dong);
        }
        Assert.Equal([101, 102, 100], order);
    }

    [Theory]
    [InlineData(500, 0)]
    [InlineData(497, 3)]
    [InlineData(485, 15)]
    public void Full_storage_stops_the_hauling(int inStock, int fits)
    {
        Simulation sim = WithKha();
        sim.State.CongTrinh[1].TonKho!["ngo"] = inStock;
        AddPile(sim, 20, 12, "go", 30);
        sim.Execute(new Sleep());
        Assert.Equal(fits, sim.State.CongTrinh[1].Ton!.GetValueOrDefault("go"));
        Assert.Equal(30 - fits, sim.State.Dong[0].So);
        sim.State.CongTrinh[1].TonKho!["ngo"] = 0; // có chỗ lại thì chở tiếp
        sim.Execute(new Sleep());
        Assert.Empty(sim.State.Dong);
    }

    [Theory]
    [InlineData(20, 10)] // còn đủ cho cả hai
    [InlineData(14, 4)]  // việc giảm còn phần còn lại
    [InlineData(10, 0)]  // hết hàng thì bỏ việc
    [InlineData(3, 0)]
    public void Player_may_take_what_is_reserved(int inPile, int carried)
    {
        Simulation sim = WithKha();
        AddPile(sim, 20, 15, "go", inPile);
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.Wait(30);
        Assert.Equal(Math.Min(10, inPile), kha.Viec!.So);
        sim.PutPlayer(20, 16, Huong.Len);
        Assert.Equal("nhat", sim.PressE());
        Assert.Equal(carried, kha.Viec?.So ?? 0);
        AddPile(sim, 16, 12, "rom", 1); // không kẹt: vẫn đi chở đống khác
        sim.Execute(new Sleep());
        Assert.Equal((carried, 1), (sim.State.CongTrinh[1].Ton!.GetValueOrDefault("go"), sim.State.CongTrinh[1].Ton!["rom"]));
        Assert.Empty(sim.State.Dong);
    }

    [Fact]
    public void Player_may_use_reserved_room_but_not_the_room_of_goods_on_a_shoulder()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.State.CongTrinh[1].TonKho!["ngo"] = 488;
        AddPile(sim, 20, 12, "go", 10);
        sim.Wait(30);
        Assert.Equal(10, kha.Viec!.So);

        sim.PutPlayer(18, 11, Huong.Len);
        sim.State.NguoiChoi.Tay = new SoHang("trung", 5); // còn 12 chỗ, Kha giữ 10
        Assert.Equal("cat_kho", sim.PressE());
        Assert.Null(sim.State.NguoiChoi.Tay);
        Assert.Equal((7, TrangThaiViec.DiLay), (kha.Viec!.So, kha.Viec.TrangThai));

        while (kha.Viec!.TrangThai == TrangThaiViec.DiLay) sim.Step(default);
        sim.State.NguoiChoi.Tay = new SoHang("trung", 1); // bảy chỗ cuối là của hàng trên vai
        Assert.Equal(Result.KHO_DAY, sim.Execute(new Interact()));
        while (kha.Viec != null) sim.Step(default);
        Assert.Equal(500, sim.State.CongTrinh[1].Ton!.Values.Sum());
    }

    [Fact]
    public void At_eleven_an_empty_handed_trip_is_dropped_but_a_loaded_one_is_finished()
    {
        const int eleven = 5 * 60 * 50;
        Simulation walking = WithKha(), carrying = WithKha();
        walking.Wait(eleven - 60);
        AddPile(walking, 14, 15, "ngo", 5);
        carrying.Wait(eleven - 60);
        AddPile(carrying, 18, 11, "ngo", 5);
        AddPile(carrying, 14, 15, "ngo", 5);

        walking.Wait(60 + 24);
        Assert.Null(walking.State.DanLang[0].Viec);
        carrying.Wait(59);
        Assert.Equal(TrangThaiViec.DangGanh, carrying.State.DanLang[0].Viec!.TrangThai);
        carrying.Wait(60);
        Assert.Equal((10, null), (carrying.State.CongTrinh[1].Ton!["ngo"], carrying.State.DanLang[0].Viec));
        foreach (Simulation sim in (Simulation[])[walking, carrying])
        {
            sim.Wait(50 * 60);
            Assert.Equal(new Tile(30, 9), sim.State.DanLang[0].O); // nghỉ trưa đúng chỗ
            Assert.Single(sim.State.Dong);
        }
    }

    [Fact]
    public void Night_puts_goods_on_shoulders_into_storage()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.Wait(Data.CanBang.BuocMoiNgay);
        VillagerSystem.PutAt(kha, new Tile(35, 20)); // còn rất xa kho lúc nửa đêm
        kha.Viec = new ViecCho(100, "go", 8, 2, TrangThaiViec.DangGanh);
        Assert.False(sim.IsHome(kha));
        sim.Execute(new Sleep());
        Assert.Equal((8, null), (sim.State.CongTrinh[1].Ton!["go"], kha.Viec));
        Assert.Contains(new HaulDelivered("chu_kha", "go", 8), sim.DrainEvents());
    }

    [Theory]
    [InlineData(488, 2)] // 14 gỗ nhưng kho chỉ còn 12 chỗ
    [InlineData(0, 4)]   // kho còn rộng nhưng đống chỉ còn 4 chưa ai giữ
    public void Two_people_never_reserve_the_same_goods_or_room(int inStock, int second)
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/dan_lang/bac_binh.json"] = files["data/dan_lang/chu_kha.json"].Replace("chu_kha", "bac_binh");
        Simulation sim = WithKha(GameData.Load(files));
        sim.State.DanLangList.Add(new TrangThaiDanLang("bac_binh", 5, StorageDoor, StorageDoor, 0, moiVe: false, viec: null, ngayVe: 1));
        AddPile(sim, 20, 12, "go", 14);
        sim.State.CongTrinh[1].TonKho!["ngo"] = inStock;
        sim.Wait(30);
        Assert.Equal([10, second], sim.State.DanLang.Select(v => v.Viec!.So));

        sim.State.CongTrinh[1].TonKho!["ngo"] = 0;
        sim.PutPlayer(20, 13, Huong.Len);
        sim.PressE(); // lấy 10, còn 4: người nhận việc sau nhường trước
        Assert.Equal([4, 0], sim.State.DanLang.Select(v => v.Viec?.So ?? 0));
    }

    [Fact]
    public void Pile_walled_in_after_the_job_began_does_not_hold_anyone()
    {
        Simulation sim = WithKha();
        AddPile(sim, 10, 5, "go", 5);
        sim.Wait(30);
        TrangThaiDanLang kha = sim.State.DanLang[0];
        Assert.NotNull(kha.Viec);
        // Bốn nhà vây kín ô (10, 5): nhà mình ở dưới, ba căn dựng thẳng vào trạng thái.
        foreach (Tile o in (Tile[])[new(6, 4), new(11, 4), new(9, 2)]) sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, "nha_tranh", o, 2));
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, "nha_tranh", new Tile(7, 6), 2));
        sim.Map.Refresh();
        Assert.All(Paths.Neighbors(new Tile(10, 5)), t => Assert.False(sim.Map.IsWalkable(t)));
        sim.Wait(48);
        Assert.Null(kha.Viec);
        AddPile(sim, 20, 12, "go", 5);
        sim.Execute(new Sleep());
        Assert.Equal(5, sim.State.CongTrinh[1].Ton!["go"]);
    }

    [Fact]
    public void Small_piles_nearby_are_gathered_into_one_load()
    {
        Simulation sim = WithKha();
        AddPile(sim, 20, 12, "go", 3);
        AddPile(sim, 21, 14, "go", 2);
        AddPile(sim, 22, 12, "rom", 9);  // món khác
        AddPile(sim, 23, 15, "go", 4);
        AddPile(sim, 24, 16, "go", 1);   // đống thứ tư, để chuyến sau
        AddPile(sim, 10, 14, "go", 1);   // quá 6 ô
        sim.Wait(30);
        ViecCho job = sim.State.DanLang[0].Viec!;
        Assert.Equal([new ChangGhe(100, 3), new(101, 2), new(103, 4)], job.Stops());
        while (!sim.DrainEvents().OfType<HaulDelivered>().Any()) sim.Step(default);
        Assert.Equal(9, sim.State.CongTrinh[1].Ton!["go"]);
        Assert.Equal([102, 104, 105], sim.State.Dong.Select(d => d.Id));
    }

    /// <summary>Lấy mất đống đầu, đống giữa, đống cuối, trước và sau khi đã có hàng trên vai: không kẹt, không mất hàng, lưu rồi nạp vẫn vậy.</summary>
    [Theory]
    [InlineData(100, false, 2)]
    [InlineData(101, false, 2)]
    [InlineData(102, false, 2)]
    [InlineData(101, true, 2)]
    [InlineData(102, true, 2)]
    public void Player_may_empty_any_pile_of_a_trip(int stolen, bool loaded, int stops)
    {
        Simulation sim = WithKha();
        foreach ((int x, int y) in ((int, int)[])[(20, 12), (21, 14), (23, 15)]) AddPile(sim, x, y, "go", 3);
        sim.Wait(30);
        TrangThaiDanLang kha = sim.State.DanLang[0];
        while (loaded && kha.Viec!.OnShoulder() == 0) sim.Step(default);
        Tile pile = sim.State.Dong.First(d => d.Id == stolen).O;
        sim.PutPlayer(pile.X, pile.Y + 1, Huong.Len);
        sim.State.NguoiChoi.DangLam = new ViecDangLam(RuleIds.Nhat, pile, Data.CanBang.StepsFor(RuleIds.Nhat) - 1);
        sim.Step(default);
        Assert.Equal(new SoHang("go", 3), sim.State.NguoiChoi.Tay);
        Assert.Equal(stops, kha.Viec!.Stops().Count + (loaded ? 1 : 0));

        Simulation reloaded = new(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.State)));
        foreach (Simulation game in (Simulation[])[sim, reloaded])
        {
            game.Execute(new Sleep());
            Assert.Equal((6, 9), (game.State.CongTrinh[1].Ton!["go"], game.State.Total("go")));
            Assert.Empty(game.State.Dong);
        }
    }

    [Fact]
    public void A_half_gathered_load_is_brought_home_at_eleven()
    {
        Simulation sim = WithKha();
        sim.Wait(5 * 60 * 50 - 180);
        AddPile(sim, 20, 12, "go", 3);
        AddPile(sim, 24, 13, "go", 3);
        sim.Wait(200);
        ViecCho job = sim.State.DanLang[0].Viec!;
        Assert.Equal((3, 0, TrangThaiViec.DangGanh), (job.OnShoulder(), job.ToPickUp(), job.TrangThai));
        while (sim.State.DanLang[0].Viec != null) sim.Step(default);
        Assert.Equal((3, 3), (sim.State.CongTrinh[1].Ton!["go"], Assert.Single(sim.State.Dong).So));
    }

    /// <summary>Chú Kha đã ở làng, nhà ở (1, 6), đang đứng ở cửa kho lúc 06:00.</summary>
    private static Simulation WithKha(GameData? data = null)
    {
        Simulation sim = Simulation.NewGame(data ?? Data);
        sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, "nha_tranh", new Tile(1, 6), 2));
        sim.State.DanLangList.Add(new TrangThaiDanLang("chu_kha", 5, StorageDoor, StorageDoor, 0, moiVe: false, viec: null, ngayVe: 1));
        sim.Map.Refresh();
        sim.State.IdKe = 100;
        return sim;
    }

    private static void AddPile(Simulation sim, int x, int y, string item, int amount) =>
        sim.State.DongList.Add(new TrangThaiDong(sim.State.IdKe++, new Tile(x, y), item, amount));
}
