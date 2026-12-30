using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Dữ liệu người chơi sẽ gặp: nạp được, và giữ đúng ý đồ ở mục 3 của MILESTONE_2_PLAN.md.</summary>
public class GameContentTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly BanDo Village = Data.BanDo["lang_cu"], Riverside = Data.BanDo["bai_song"];

    /// <summary>Tám người hàng xóm nói bằng lời của mình, nhất là khi từ chối: ai có thể từ chối vì lẽ gì thì phải có câu cho lẽ ấy.</summary>
    [Fact]
    public void Every_neighbour_speaks_for_themselves()
    {
        DisplayData display = DisplayData.Load(RealData.TogetherFiles(), GameData.Load(RealData.TogetherFiles()));
        BanChoi crowd = GameData.Load(RealData.TogetherFiles()).BanChoi;
        foreach (NguoiBanChoi who in crowd.Nguoi.Take(crowd.SoNguoi))
        {
            List<string> needed = ["lan_dau", "chao", "nhan", "qua_thich", "qua", "xin", "cam_on", "goi_y", "nho.tuoi", "nho.tang", "nho.giup", "nho.sang_giup", "loi.DA_GIUP", "loi.CHUA_CO_NHA", "loi.NO_CONG"];
            if (who.CanQuen > 1) needed.Add("loi.CHUA_QUEN");
            if (who.Ranh != null) needed.Add("loi.CHUA_RANH");
            if (who.KhongNhan != null) needed.Add("loi.KHONG_THICH");
            Assert.All(needed, key => Assert.True(display.Chu.ContainsKey($"hang_xom.{who.Id}.{key}"), $"hang_xom.{who.Id}.{key}"));
        }
    }

    [Fact]
    public void Every_file_loads_and_every_word_is_there()
    {
        DisplayData display = DisplayData.Load(RealData.Files(), Data);
        Assert.Equal("Nhà tranh", display.Chu["cong_trinh.nha_tranh"]);
        Simulation sim = Simulation.NewGame(Data);
        StateCheck.Run(Data, sim.State);
        Assert.Equal(["lang_cu", "bai_song", "doi_tre", "dong_ben_song"], sim.State.Vung.Select(v => v.VungId));
    }

    /// <summary>Hộ đầu tiên phải về được trước khi ngô chín, nên rơm và gỗ của căn nhà đầu có đủ quanh làng từ ngày một.</summary>
    [Fact]
    public void First_house_can_be_gathered_around_the_village_on_day_one()
    {
        IReadOnlyDictionary<string, int> cost = Data.CongTrinh["nha_tranh"].ChiPhi;
        Assert.All(cost, c => Assert.True(Around(Village).GetValueOrDefault(c.Key) >= c.Value, $"{c.Key}: cần {c.Value}, có {Around(Village).GetValueOrDefault(c.Key)}"));
    }

    [Fact]
    public void First_seeds_fill_the_dry_field_exactly() =>
        Assert.Equal(Count(Village, Data.ODat["ruong"].KyHieu), Data.CanBang.BanDau["hat_ngo"]);

    /// <summary>Hạt nào cũng phải có chỗ mua thêm, và chuyến thuyền đầu tiên tới khi người chơi còn đang háo hức.</summary>
    [Fact]
    public void Boat_sells_every_seed_and_comes_early()
    {
        Assert.All(Data.Cay.Values, c => Assert.Contains(c.Hat, Data.Thuyen.Ban.Keys));
        Assert.True(Data.Thuyen.NgayGhe["xuan"][0] <= 4);
        Assert.NotNull(Riverside.BenDo);
    }

    /// <summary>Mùa nào ruộng cạn và ruộng nước cũng phải có cây để gieo, không thì đất bỏ không cả mùa.</summary>
    [Fact]
    public void Every_season_has_something_to_sow_in_every_field() =>
        Assert.All(Data.ThoiTiet.CacMua, season => Assert.All(Data.ODat.Values.Where(o => o.Gieo), field =>
            Assert.Contains(Data.Cay.Values, c => c.Ngap == Data.GroundOf(field.KyHieu, season).Ngap && c.Mua.Contains(season))));

    /// <summary>Mua của thuyền rồi bán lại cho thuyền thì không được lời, nếu không ai cũng chỉ đứng ở bến.</summary>
    [Fact]
    public void Nothing_can_be_resold_to_the_boat_for_profit() =>
        Assert.All(Data.Thuyen.Ban, b => Assert.True(!Data.Thuyen.ThuMua.TryGetValue(b.Key, out int price) || price < b.Value));

    /// <summary>Câu cá để thư giãn, không phải để làm giàu: cả khi bấm trúng mọi lần, một phút câu vẫn kém xa một phút làm ruộng.</summary>
    [Fact]
    public void Fishing_pays_less_than_farming()
    {
        double seconds = Data.CanBang.CauCa.GiayCho.Average();
        double best = Data.ThoiTiet.CacMua.SelectMany(season => new[] { false, true }, (season, rain) => (season, rain)).SelectMany(_ => Enumerable.Range(6, 18), (day, hour) =>
        {
            (string season, bool rain) = day;
            Ca[] biting = [.. Data.Ca.Where(f => f.Cu == null && f.Bites("song", season, new ClockTime(hour * 60), rain))];
            return biting.Sum(f => (double)f.HeSo * Data.Thuyen.ThuMua[f.Mon]) / biting.Sum(f => f.HeSo) / seconds;
        }).Max();
        Cay corn = Data.Cay["ngo"];
        double work = Data.CanBang.GiayLam["gieo"] + corn.SoDemChin * Data.CanBang.GiayLam["tuoi"] + Data.CanBang.GiayLam["gat"] + 4 / Data.CanBang.NguoiChoi.TocDo;   // mỗi việc đi thêm một ô
        double farm = corn.Ra.Sum(g => g.Value * Data.Thuyen.ThuMua[g.Key]) / work;
        Assert.True(best < farm / 2, $"Câu cá được {best * 60:0} xu mỗi phút, ngô được {farm * 60:0}.");
    }

    /// <summary>Mọi thứ cây cỏ quanh làng đều có lại, nên không bao giờ kẹt vì hết vật liệu.</summary>
    [Fact]
    public void Every_resource_comes_back()
    {
        Assert.All(Data.TaiNguyen.Values, r => Assert.NotNull(r.MocLai));
        Assert.True(Around(Riverside)["dat_set"] >= 30);   // đủ một sân phơi trong một chuyến
        Assert.False(Riverside.DungNha);
    }

    /// <summary>Đá ở cấp 1 và 2 chỉ có dưới ba nền hoang. Phải đủ một cái giếng rồi một kho chung, nếu không thì kẹt.</summary>
    [Fact]
    public void Ruins_hold_enough_stone_for_the_well_and_the_common_storage()
    {
        int stone = Village.NenHoang.SelectMany(n => Data.NenHoang[n.Loai].Lop).Sum(l => l.Ra.GetValueOrDefault("da"));
        Assert.True(stone >= Data.CongTrinh["gieng"].ChiPhi["da"] + Data.CongTrinh["kho_chung"].ChiPhi["da"], $"Chỉ có {stone} đá.");
    }

    /// <summary>
    /// Kho nhỏ có sẵn phải chứa nổi vật liệu của từng công trình, kể cả khi chưa có kho nào khác. Từ cấp 3 trở lên thì làng đã phải
    /// có thêm kho chung, nên tính cả hai.
    /// </summary>
    [Fact]
    public void First_storage_can_hold_the_cost_of_every_building() =>
        Assert.All(Data.CanBang.DungDuoc, id => Assert.True(Data.CongTrinh[id].ChiPhi.Values.Sum() <= Data.CongTrinh["kho_nho"].Kho!.SucChua + (Data.CongTrinh[id].CapLang > 2 ? Data.CongTrinh["kho_chung"].Kho!.SucChua : 0), id));

    /// <summary>Mục 3 của kế hoạch: hai hộ và kho thóc thì thành Xóm có khói bếp, thêm bốn hộ, kho chung và quán nước thì thành Làng nhỏ.</summary>
    [Fact]
    public void Each_level_opens_its_buildings()
    {
        Assert.Equal(("xom_co_khoi_bep", 2), (Data.CapLang[1].Id, Data.CapLang[1].HoMoi));
        Assert.Equal((1, 10, 20, 5), (Data.Thuyen.LotOf(Data.Mon["cay_giong_buoi"]), Data.Thuyen.LotOf(Data.Mon["tre"]), Data.Thuyen.LotOf(Data.Mon["gach"]), Data.Thuyen.LotOf(Data.Mon["ma_lua"])));
        Assert.Equal(("lang_nho", 4), (Data.CapLang[2].Id, Data.CapLang[2].HoMoi));
        Assert.Equal(["kho_chung", "quan_nuoc", "cong_lang", "chuong_heo", "ao_ca", "xuong_moc", "ban_che_tre"], Data.CanBang.DungDuoc.Where(id => Data.CongTrinh[id].CapLang == 2));
        Assert.Equal(["lo_gach", "coi_xay", "chuong_trau", "duong_gach", "muong_nuoc", "cau_go"], Data.CanBang.DungDuoc.Where(id => Data.CongTrinh[id].CapLang == 3));
        Assert.Equal([("lang_nghe", 6), ("lang_co_hoi", 8)], Data.CapLang.Skip(3).Select(level => (level.Id, level.HoMoi)));
        Assert.Equal(["bep_lang", "nha_ngoi_ba_gian", "cho_lang"], Data.CanBang.DungDuoc.Where(id => Data.CongTrinh[id].CapLang == 4));
        Assert.Equal(["dinh_lang"], Data.CanBang.DungDuoc.Where(id => Data.CongTrinh[id].CapLang == 5));
    }

    /// <summary>Vật liệu nào của làng không tự làm ra được thì thuyền phải bán, không thì công trình ấy mãi không dựng được.</summary>
    [Fact]
    public void Every_material_can_be_found_or_bought()
    {
        HashSet<string> found =
        [
            .. Data.TaiNguyen.Values.SelectMany(r => r.Ra.Keys), .. Data.Cay.Values.SelectMany(c => c.Ra.Keys), .. Data.NenHoang.Values.SelectMany(n => n.Lop).SelectMany(l => l.Ra.Keys),
            .. Data.Thuyen.Ban.Keys,
        ];
        Assert.All(Data.CanBang.DungDuoc.SelectMany(id => Data.CongTrinh[id].ChiPhi.Keys), item => Assert.Contains(item, found));
    }

    /// <summary>Cổng đặt được ngang lối xuống bến sông, chỗ thuyền buôn đi lên.</summary>
    [Fact]
    public void Gate_fits_over_the_way_to_the_river()
    {
        Simulation sim = Simulation.NewGame(Data);
        LoiDi way = Village.LoiDi[0];
        Assert.Equal(Result.CHUA_DU_CAP, sim.Check(new PlaceBuilding("cong_lang", new Tile(way.O.X - 1, way.O.Y - 2))));
        CongTrinh gate = Data.CongTrinh["cong_lang"];
        Assert.All(gate.FootprintAt(new Tile(way.O.X - 1, way.O.Y - 2)), t => Assert.True(gate.FitsOn(sim.Map.GroundAt(t)) && sim.Map.ResourceAt(t) == null));
    }

    /// <summary>Có người ở sẵn để chỉ việc từ sáng đầu tiên, và người đó nhận mọi món đồ cũ dưới các nền hoang.</summary>
    [Fact]
    public void Somebody_is_here_from_the_start_and_wants_every_relic()
    {
        TrangThaiDanLang elder = Assert.Single(Simulation.NewGame(Data).State.DanLang);
        DanLang def = Data.DanLang[elder.Loai];
        Assert.Superset(Data.BanDo.Values.SelectMany(m => m.NenHoang).Select(n => n.DoCu).ToHashSet(), def.NhanDoCu!.ToHashSet());
        Assert.All(Data.DanLang.Values, person => Assert.NotNull(person.Loi));
        Assert.Contains(def.Loi!, l => l.Khi?.ChuaCoNguoi == "co_may");           // phải có người mách cách đón hộ thứ hai
    }

    /// <summary>Ba điều đích của M2-T7 trên dữ liệu thật: hai hộ về được, người chơi không đụng tới chuồng, trứng vẫn về kho.</summary>
    [Fact]
    public void Two_households_come_and_the_animals_look_after_themselves()
    {
        Simulation sim = Simulation.NewGame(Data);
        (sim.State.CongTrinh[1].TonKho!["go"], sim.State.CongTrinh[1].TonKho!["rom"], sim.State.CongTrinh[1].TonKho!["ngo"]) = (170, 100, 30);
        foreach (string id in (string[])["nha_tranh", "nha_tranh", "chuong_ga"])
            Assert.Contains(Village.KichThuoc.TilesFrom(new Tile(0, 0)), t => sim.Execute(new PlaceBuilding(id, t)) == Result.OK);   // chỗ đầu tiên dựng được, để đổi bố cục không phải sửa kiểm thử
        while (sim.State.DanLang.Count < 3)
        {
            Assert.True(sim.State.Ngay <= 4, "Hai nhà và chuồng đã xong mà chưa đủ người về.");
            sim.Execute(new Sleep());
        }
        Assert.Equal(0, sim.NextLevel!.Households);
        Assert.Equal(20, sim.CarryLimit);

        int coop = sim.State.CongTrinh.Single(c => c.Loai == "chuong_ga").Id;
        for (int i = 0; i < 3; i++) sim.State.VatNuoiList.Add(new TrangThaiVatNuoi(sim.State.IdKe++, "ga", coop, daAn: false));
        for (int day = 0; day < 4; day++) sim.Execute(new Sleep());
        Assert.Equal((30 - 12, 9), (sim.InStock("ngo"), sim.InStock("trung")));   // bốn lần ăn, ba lứa trứng đã về kho, lứa sáng nay còn ở cửa chuồng
    }

    /// <summary>Xếp lại bản đồ thì không được để ruộng, cây hay bụi cỏ nằm ở chỗ chẳng bao giờ tới được. Cây phía trong thì chặt dần từ ngoài vào.</summary>
    [Fact]
    public void Every_field_and_resource_can_be_reached()
    {
        Simulation sim = Simulation.NewGame(Data);
        foreach (TrangThaiVung region in sim.State.Vung)
        {
            BanDo def = Data.BanDo[region.BanDo];
            VillageMap map = new(Data, sim.State, region);
            IReadOnlyDictionary<Tile, int> reached = Paths.DistancesFrom(def.LoiVao, t => map.IsWalkable(t) || (map.Contains(t) && map.ResourceAt(t) != null));
            Assert.All(def.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => map.GroundAt(t).Gieo || map.ResourceAt(t) != null), t => Assert.Contains(t, reached.Keys));
        }
    }

    /// <summary>Tổng mọi thứ lấy được từ tài nguyên của một vùng.</summary>
    private static Dictionary<string, int> Around(BanDo map) =>
        Data.TaiNguyen.Values.SelectMany(r => r.Ra.Select(g => (g.Key, Amount: g.Value * Count(map, r.KyHieu))))
            .GroupBy(g => g.Key).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

    private static int Count(BanDo map, char symbol) => map.Nen.Sum(row => row.Count(c => c == symbol));
}
