using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;
using static VeLang.Tests.LevelThreeTests;

namespace VeLang.Tests;

/// <summary>Mốc 4 đợt bốn: hai vùng mới, cầu, chợ, bếp, đình, và những nhà có nhiều người ở, trên dữ liệu thật.</summary>
public class LevelFiveTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());

    /// <summary>Bãi trống phía nam làng, hàng 25 tới 35.</summary>
    private static readonly Tile Spot = new(2, 25), SecondSpot = new(8, 25), ThirdSpot = new(15, 30);

    private static readonly Tile Bridge = new(35, 12);

    [Fact]
    public void Hill_opens_with_the_second_level_and_leads_back()
    {
        Simulation sim = Stocked();
        sim.PutPlayer(13, 1, Huong.Len);
        Walk(sim, 0, -1, 60);
        Assert.Equal(("lang_cu", RuleIds.LoiDong + "doi_tre"), (sim.Region.VungId, sim.LookingAt()));

        MakeLevelTwo(sim);
        Walk(sim, 0, -1, 5);
        Assert.Equal("doi_tre", sim.Region.VungId);
        Assert.False(Data.BanDo["doi_tre"].DungNha);
        Walk(sim, 0, 1, 60);
        Assert.Equal("lang_cu", sim.Region.VungId);
        StateCheck.Run(Data, sim.State);
    }

    /// <summary>Đủ tre và đá cho những thứ trước đây chỉ mua được của thuyền.</summary>
    [Fact]
    public void Hill_has_bamboo_stone_and_greens()
    {
        BanDo hill = Data.BanDo["doi_tre"];
        int Total(string item) => hill.Nen.SelectMany(row => row).Sum(c => Data.TaiNguyen.Values.FirstOrDefault(r => r.KyHieu == c)?.Ra.GetValueOrDefault(item) ?? 0);
        Assert.True(Total("tre") >= 50 && Total("da") >= 60 && Total("go") >= 150 && Total("rau_rung") >= 10, $"{Total("tre")} tre, {Total("da")} đá, {Total("go")} gỗ, {Total("rau_rung")} rau");
    }

    [Fact]
    public void Bridge_fits_one_place_and_opens_the_other_bank_when_finished()
    {
        Simulation sim = Stocked(("go", 60));
        MakeLevelTwo(sim, level: 3);
        Assert.Equal(Bridge, Data.BridgeSpot("lang_cu", "cau_go"));
        Assert.Equal(Result.SAI_CHO_CAU, sim.Check(new PlaceBuilding("cau_go", Bridge with { X = 34 })));
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding("cau_go", new Tile(0, 0))));
        Assert.Equal(Result.O_KHONG_XAY_DUOC, sim.Check(new PlaceBuilding("nha_tranh", new Tile(35, 12))));
        // Chỗ bước lên cầu ở ô (34, 13) phải chừa lại, kể cả khi chưa bắc cầu.
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("chuong_ga", new Tile(32, 12))));
        Assert.Equal(Result.CHAN_DUONG, sim.Check(new PlaceBuilding("hang_rao_tre_doc", new Tile(34, 12))));
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding("cau_go", Bridge)));
        Assert.False(sim.Map.IsWalkable(new Tile(37, 13)));
        while (!Data.CongTrinh["cau_go"].IsFinished(sim.State.CongTrinh[^1].DemDaQua)) sim.Execute(new Sleep());

        sim.PutPlayer(34, 13, Huong.Phai);
        Walk(sim, 1, 0, 120);
        Assert.Equal("dong_ben_song", sim.Region.VungId);
        StateCheck.Run(Data, sim.State);
        Walk(sim, -1, 0, 120);
        Assert.Equal("lang_cu", sim.Region.VungId);
        StateCheck.Run(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot())));
    }

    /// <summary>Bản lưu cũ có thể đã dựng nhà bịt chỗ hở của lũy tre, trước khi có lối lên đồi. Bản lưu ấy vẫn phải mở được, và dời nhà đi là có lối.</summary>
    [Fact]
    public void Save_with_a_house_on_the_new_way_still_opens()
    {
        Simulation sim = Stocked();
        TrangThaiCongTrinh house = Put(sim, "nha_tranh", new Tile(12, 2));
        sim.State.VungList.RemoveAll(v => v.VungId is "doi_tre" or "dong_ben_song");
        Simulation loaded = Load(sim);
        Assert.Equal(4, loaded.State.Vung.Count);
        loaded = Load(loaded);
        Assert.Equal(Result.CHAN_DUONG, loaded.Check(new MoveBuilding(house.Id, new Tile(12, 2))));
        Assert.Equal(Result.OK, loaded.Execute(new MoveBuilding(house.Id, ThirdSpot)));
    }

    [Fact]
    public void Market_day_pays_more_and_other_days_need_somebody_there()
    {
        PhienCho rules = Data.CongTrinh["cho_lang"].PhienCho!;
        Simulation sim = Stocked(("gao", 30), ("com_trang", 10));
        TrangThaiCongTrinh market = Put(sim, "cho_lang", Spot);
        sim.State.Ngay = 3;
        StandAtDoor(sim, market);
        Assert.Null(sim.PeekInteract());
        Assert.Equal("cho_lang", sim.LookingAt());
        Assert.Equal(5, sim.NextMarketDay("cho_lang"));

        Move(sim, "chi_sen", Put(sim, "nha_tranh", SecondSpot));
        Assert.Equal(Result.CHON_MON, sim.Execute(new Interact()));
        Assert.Equal((true, false, Data.Thuyen.ThuMua["gao"], rules.ThuMua["com_trang"]), (sim.ShopHere()!.IsMarket, sim.ShopHere()!.IsBusyDay, sim.ShopHere()!.ThuMua["gao"], sim.ShopHere()!.ThuMua["com_trang"]));
        Assert.Equal(Result.OK, sim.Execute(new SellGoods("gao", 10)));
        Assert.Equal(60, sim.State.Xu);

        sim.State.Ngay = 5;
        Assert.True(sim.IsMarketDay);
        Assert.Equal((8, 10), (sim.ShopHere()!.ThuMua["gao"], sim.ShopHere()!.ThuMua["com_trang"]));   // 6 và 8 xu, thêm một phần tư
        sim.Execute(new SellGoods("com_trang", 10));
        Assert.Equal(60 + 6 * 10 + 4 * 7, sim.State.Xu);   // quá hạn 6 phần thì còn hai phần ba giá
        Assert.Equal(Result.OK, sim.Execute(new BuyItem("hat_ngo", 5)));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new BuyAnimal("ga")));
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new BuyItem("gach", 1)));
    }

    /// <summary>Mua của thuyền hay của chợ rồi bán lại ngày phiên thì không được lời.</summary>
    [Fact]
    public void Nothing_can_be_resold_at_the_market_for_profit()
    {
        PhienCho rules = Data.CongTrinh["cho_lang"].PhienCho!;
        foreach ((string item, int cost) in Data.Thuyen.Ban.Concat(rules.Ban))
            if (Data.Thuyen.ThuMua.TryGetValue(item, out int price)) Assert.True(Math.Ceiling(price * rules.GiaHon) <= cost, item);
    }

    /// <summary>Nấu lên thì được giá hơn nguyên liệu, nhưng không gấp đôi, để ruộng vẫn là gốc.</summary>
    [Fact]
    public void Cooking_is_worth_a_little_more_than_the_ingredients()
    {
        PhienCho rules = Data.CongTrinh["cho_lang"].PhienCho!;
        Assert.All(Data.CongTrinh["bep_lang"].CheBien!.CongThuc, recipe =>
        {
            double from = recipe.Vao.Sum(g => g.Value * Data.Thuyen.ThuMua[g.Key]), into = recipe.Ra.Sum(g => g.Value * rules.ThuMua[g.Key]);
            Assert.InRange(into / from, 1.1, 1.8);
        });
    }

    /// <summary>Con cái, cha mẹ về ở chung với người đứng đầu hộ, nên không chiếm thêm nhà và không tính thêm hộ.</summary>
    [Fact]
    public void Families_share_one_house_and_count_as_one_household()
    {
        Simulation sim = Stocked();
        Put(sim, "bep_lang", Spot);
        Put(sim, "kho_thoc", new Tile(2, 31));
        Put(sim, "chuong_trau", ThirdSpot);
        Move(sim, "chu_kha", Put(sim, "nha_tranh", new Tile(8, 31)));
        Move(sim, "bac_dien", Put(sim, "nha_tranh", SecondSpot));
        TrangThaiCongTrinh house = Put(sim, "nha_ngoi_ba_gian", new Tile(20, 30));
        sim.Execute(new Sleep());
        TrangThaiDanLang At(string id) => sim.State.DanLang.Single(v => v.Loai == id);
        Assert.Equal((house.Id, house.Id), (At("co_nep").Nha, At("cu_ti").Nha));
        Assert.Equal(At("bac_dien").Nha, At("chi_tham").Nha);
        Assert.NotEqual(At("co_nep").O, At("cu_ti").O);
        Assert.Equal((6, "lang_nho", 1), (sim.State.DanLang.Count, sim.NextLevel!.LevelId, sim.NextLevel.Households));   // sáu người, mà chỉ ba hộ mới trong bốn hộ cần có
    }

    [Fact]
    public void Fisherman_leaves_the_catch_at_the_door_and_works_by_the_water()
    {
        Simulation sim = Stocked();
        TrangThaiCongTrinh house = Put(sim, "nha_tranh", new Tile(22, 30));
        Move(sim, "ong_chai", house);
        sim.Execute(new Sleep());
        Assert.Equal(new SoHang("ca_ro", 2), sim.State.Dong.Where(d => d.O == Door(house)).Select(d => new SoHang(d.Mon, d.So)).Single());
        TrangThaiDanLang fisher = sim.State.DanLang.Single(v => v.Loai == "ong_chai");
        bool fished = false;
        for (int i = 0; i < StepAt(11); i++)
        {
            sim.Step(default);
            if (sim.PoseOf(fisher) is not { Kind: "cau_ca" } pose) continue;
            fished = true;
            Assert.True(sim.Map.GroundAt(pose.Toward).Cau);
            Assert.Null(fisher.Viec);
        }
        Assert.True(fished);
    }

    [Fact]
    public void Hall_ends_the_story_once_and_the_game_goes_on()
    {
        Simulation sim = Stocked();
        TrangThaiCongTrinh hall = Put(sim, "dinh_lang", Spot);
        hall.DemDaQua = Data.CongTrinh["dinh_lang"].SoDem - 1;
        sim.DrainEvents();
        sim.Execute(new Sleep());
        Assert.Equal("dinh_lang", Assert.Single(sim.DrainEvents().OfType<StoryCompleted>()).DefId);
        sim.Execute(new Sleep());
        Assert.Empty(sim.DrainEvents().OfType<StoryCompleted>());
    }

    /// <summary>Làng cấp 5 có đủ đất ở làng cũ và cánh đồng bên kia sông.</summary>
    [Fact]
    public void There_is_room_for_everything_of_level_five()
    {
        Simulation sim = Stocked();
        TrangThaiVung home = sim.Region;
        string[] plan = ["nha_tranh", "chuong_ga", "san_phoi", "gieng", "nha_tranh", "kho_thoc", "nha_tranh", "kho_chung", "quan_nuoc", "nha_tranh", "chuong_heo", "ao_ca", "xuong_moc", "lo_gach", "nha_tranh", "coi_xay", "chuong_trau", "nha_tranh",
            "bep_lang", "cho_lang", "nha_ngoi_ba_gian", "nha_ngoi_ba_gian", "dinh_lang"];
        foreach (string id in plan)
        {
            sim.PutPlayer(1, 13, Huong.Phai);
            if (!TryPut(id))
            {
                sim.State.NguoiChoi.VungId = "dong_ben_song";
                Simulation there = new(Data, sim.State);
                Assert.Same(home, sim.Region);
                sim = there;
                Assert.True(TryPut(id), $"Hết chỗ cho {id}.");
                sim.State.NguoiChoi.VungId = "lang_cu";
                sim = new Simulation(Data, sim.State);
            }
        }

        bool TryPut(string id)
        {
            foreach (Tile t in new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0)))
            {
                if (!(sim.Check(new PlaceBuilding(id, t)) is Result.OK or Result.CHUA_DU_CAP or Result.THIEU_VAT_LIEU && FitsFree(sim, id, t))) continue;
                Put(sim, id, t);
                return true;
            }
            return false;
        }
    }

    [Theory]
    [InlineData("data/ban_do/lang_cu.json", "\"cap_lang\": 2", "\"cap_lang\": 9", "loi_di[1].mo_khi.cap_lang")]
    [InlineData("data/ban_do/lang_cu.json", "{\"cong_trinh\": \"cau_go\"}", "{\"cong_trinh\": \"gieng\"}", "loi_di[2].mo_khi.cong_trinh")]
    [InlineData("data/cong_trinh/cho_lang.json", "1.25", "0.5", "phien_cho.gia_hon")]
    [InlineData("data/cong_trinh/cho_lang.json", "\"com_trang\": 8", "\"gao\": 8", "phien_cho.thu_mua.gao")]
    [InlineData("data/dan_lang/cu_ti.json", "\"o_cung\": \"co_nep\"", "\"o_cung\": \"thay_khue\"", "ve_khi.o_cung")]
    [InlineData("data/dan_lang/chi_sen.json", "\"ngoi_cho\": \"cho_lang\"", "\"ngoi_cho\": \"gieng\"", "ngoi_cho")]
    [InlineData("data/dan_lang/ong_chai.json", "\"gan\": \"nuoc\"", "\"gan\": \"bien\"", "viec_vat[0].gan")]
    public void Bad_data_is_reported(string file, string find, string replace, string key)
    {
        Dictionary<string, string> files = RealData.Files();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    /// <summary>Đủ hộ và công trình để làng ở đúng cấp này, đặt ngoài đồng bên kia sông cho khỏi vướng.</summary>
    private static void MakeLevelTwo(Simulation sim, int level = 2)
    {
        TrangThaiVung far = sim.State.Vung.Single(v => v.VungId == "dong_ben_song");
        string[] people = ["chu_kha", "co_may", "bac_dien", "anh_doan"], buildings = ["kho_thoc", "kho_chung", "quan_nuoc"];
        for (int i = 0; i < level * 2 - 2; i++)
        {
            TrangThaiCongTrinh house = Add("nha_tranh", new Tile(((int[])[3, 11, 17, 22])[i], 16));
            far.DanLangList.Add(new TrangThaiDanLang(people[i], house.Id, Door(house), Door(house), 0, moiVe: false, viec: null, ngayVe: 1));
        }
        for (int i = 0; i < (level == 2 ? 1 : 3); i++) Add(buildings[i], new Tile(6 + 5 * i, 20));
        Assert.Equal(level, sim.Level);

        TrangThaiCongTrinh Add(string id, Tile t)
        {
            TrangThaiCongTrinh c = new(sim.State.IdKe++, id, t, Data.CongTrinh[id].SoDem, Data.CongTrinh[id].Kho == null ? null : new Dictionary<string, int>());
            far.CongTrinhList.Add(c);
            return c;
        }
    }

    /// <summary>Đi về một phía tới khi sang vùng khác, nhiều nhất chừng này bước.</summary>
    private static void Walk(Simulation sim, int dx, int dy, int steps)
    {
        string from = sim.Region.VungId;
        for (int i = 0; i < steps && sim.Region.VungId == from; i++) sim.Step(new MoveInput(dx, dy));
    }

    private static Simulation Load(Simulation sim)
    {
        GameState state = GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()));
        StateCheck.Run(Data, state);
        return new Simulation(Data, state);
    }
}
