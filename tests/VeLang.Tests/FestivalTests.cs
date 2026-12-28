using System.Collections.Concurrent;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;
using static VeLang.Tests.LevelThreeTests;

namespace VeLang.Tests;

/// <summary>Đợt năm của Mốc 4: bốn ngày hội, chạy trên một ngôi làng đủ mười hai người và đủ công trình.</summary>
public class FestivalTests
{
    private const string Host = "ba_to", Hall = "hoi_lang", Lotus = "dem_sen", Moon = "trung_thu", Tet = "cho_tet";
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly int[] Hours = [10, 12, 15, 18, 20, 22];

    /// <summary>Một ngày hội chạy từ sáng, dừng lại chép ở các giờ cần xem. Dùng chung cho mọi kiểm thử vì chạy một ngày đông người khá lâu.</summary>
    private static readonly ConcurrentDictionary<string, Lazy<IReadOnlyDictionary<int, GameState>>> Days = new();

    public static TheoryData<string> All => [.. Data.NgayHoi.Values.Where(f => f.Ngay != null).Select(f => f.Id)];

    [Fact]
    public void There_is_one_festival_each_season() =>
        Assert.Equal(Data.ThoiTiet.CacMua, Data.NgayHoi.Values.Select(f => f.Mua).OfType<string>());

    [Theory, MemberData(nameof(All))]
    public void The_whole_village_comes_in_time_for_the_meal(string festival)
    {
        Simulation sim = At(festival, 12);
        Assert.Equal(12, sim.Region.DanLang.Count);
        Assert.All(sim.Region.DanLang, v => Assert.True(sim.IsCelebrating(v) && v.O == v.OToi && sim.PoseOf(v) is { Seated: true }, v.Loai));
        Assert.Distinct(sim.Region.DanLang.Select(v => v.O));
        Assert.DoesNotContain(sim.Festival!.Things, thing => !thing.Def.Tren && sim.Region.DanLang.Any(v => v.O == thing.Tile));
    }

    /// <summary>Người trông vật nuôi vẫn cho ăn trước khi ra chỗ hội, nên hội không làm mất trứng hay phân bón.</summary>
    [Theory, MemberData(nameof(All))]
    public void Animals_are_fed_and_everyone_goes_home_at_night(string festival)
    {
        Assert.All(At(festival, 10).Region.VatNuoi, a => Assert.True(a.DaAn));
        Simulation night = At(festival, 22);
        Assert.All(night.Region.DanLang, v => Assert.True(night.IsHome(v), v.Loai));
    }

    [Theory, MemberData(nameof(All))]
    public void Special_jobs_are_shown(string festival)
    {
        Simulation sim = At(festival, 10);
        foreach ((string person, string pose) in Data.NgayHoi[festival].Buoi[0].Rieng!)
            Assert.Equal(pose, sim.PoseOf(sim.Region.DanLang.Single(v => v.Loai == person))?.Kind);
    }

    [Fact]
    public void Tug_of_war_has_two_equal_teams_facing_each_other()
    {
        Simulation sim = At(Hall, 15);
        TrangThaiDanLang[] pulling = [.. sim.Region.DanLang.Where(v => sim.PoseOf(v)?.Kind == RuleIds.KeoCo)];
        Assert.True(pulling.Length >= 6, $"Chỉ có {pulling.Length} người kéo.");
        int middle = sim.PoseOf(pulling[0])!.Value.Toward.X;
        Assert.Single(pulling.Select(v => v.O.Y).Distinct());
        Assert.Equal(pulling.Count(v => v.O.X < middle), pulling.Count(v => v.O.X > middle));
        Assert.DoesNotContain(pulling, v => v.Loai == Host);
    }

    [Fact]
    public void The_lantern_procession_walks_out_and_back()
    {
        Simulation sim = At(Moon, 15);
        TrangThaiCongTrinh stall = sim.Region.CongTrinh.Single(c => c.Loai == "quan_nuoc");
        TrangThaiDanLang child = sim.Region.DanLang.Single(v => v.Loai == Data.NgayHoi[Moon].Buoi.Single(b => b.Kieu == RuleIds.Ruoc).DanDau);
        int farthest = 0, walking = 0;
        while (sim.State.BuocTrongNgay < StepAt(19))
        {
            sim.Wait(500);
            farthest = Math.Max(farthest, ChoreSystem.Distance(child.O, Door(stall)));
            walking = Math.Max(walking, sim.Region.DanLang.Count(v => v.O != v.OToi));
        }
        Assert.True(farthest >= 8, $"Đám rước chỉ đi xa {farthest} ô.");
        Assert.True(walking >= 8, $"Nhiều nhất chỉ {walking} người cùng đi.");
        sim.Wait(StepAt(20) - StepAt(19));
        Assert.All(sim.Region.DanLang, v => Assert.True(sim.PoseOf(v)?.Seated, v.Loai));
    }

    /// <summary>Thiếu công trình thì hôm đó là ngày thường, không ai nhắc tới hội.</summary>
    [Theory, MemberData(nameof(All))]
    public void Without_its_building_the_day_is_ordinary(string festival)
    {
        Simulation sim = Village(festival, 0);
        sim.Region.CongTrinhList.RemoveAll(c => c.Loai == Data.NgayHoi[festival].Tai);
        sim.Map.Refresh();
        Assert.Null(sim.Festival);
        Assert.DoesNotContain(sim.Region.DanLang, sim.IsCelebrating);
    }

    /// <summary>Đình dựng bên kia sông thì làng cũ vẫn có hội, ở chỗ cả làng hay ngồi.</summary>
    [Fact]
    public void A_hall_across_the_river_still_gives_the_village_its_festival()
    {
        Simulation sim = Village(Hall, 0);
        TrangThaiCongTrinh hall = sim.Region.CongTrinh.Single(c => c.Loai == "dinh_lang"), stall = sim.Region.CongTrinh.Single(c => c.Loai == "quan_nuoc");
        sim.Region.CongTrinhList.Remove(hall);
        sim.State.Vung.Single(v => v.VungId == "dong_ben_song").CongTrinhList.Add(hall);
        sim.Map.Refresh();
        sim.Wait(StepAt(12));
        Assert.All(sim.Region.DanLang, v => Assert.True(sim.IsCelebrating(v) && ChoreSystem.Distance(v.O, Door(stall)) <= 8, v.Loai));
        Assert.All(sim.Festival!.Things, t => Assert.True(ChoreSystem.Distance(t.Tile, Door(stall)) <= 12, t.Def.Hinh));
        Assert.NotEmpty(sim.Festival.Things);
    }

    [Fact]
    public void Lanterns_go_up_the_evening_before()
    {
        Simulation sim = Village(Tet, -1);
        Assert.True(sim.Festival is { Now: null, Things.Count: 0 });
        sim.State.BuocTrongNgay = StepAt(17);
        Assert.NotEmpty(sim.Festival!.Things);
        Assert.All(sim.Festival.Things, t => Assert.Equal("den_long", t.Def.Hinh));
        Assert.Null(Village(Tet, -2).Festival);
        Assert.Null(Village(Tet, 1).Festival);
    }

    /// <summary>Góp từ hôm trước hay trong ngày đều được, kho và tiền trả đúng chừng ấy, và chỗ hội bày thêm.</summary>
    [Theory, MemberData(nameof(All))]
    public void Every_gift_can_be_given_once_and_is_shown(string festival)
    {
        foreach (int day in (int[])[-1, 0])
        {
            Simulation sim = Village(festival, day);
            Meet(sim, Host);
            foreach (GopHoi gift in Data.NgayHoi[festival].Gop)
            {
                IReadOnlyDictionary<string, int> goods = gift.Mon ?? new Dictionary<string, int>();
                int[] before = [.. goods.Keys.Select(sim.InStock)];
                int money = sim.State.Xu;
                Assert.Contains(sim.TalkHere()!.FestivalGifts, g => g.Id == gift.Id);
                Assert.Equal(Result.OK, sim.Execute(new GiveToFestival(gift.Id)));
                Assert.Equal(money - gift.Xu, sim.State.Xu);
                Assert.Equal(before.Zip(goods.Values, (had, given) => had - given), goods.Keys.Select(sim.InStock));
                Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveToFestival(gift.Id)));
            }
            Assert.Empty(sim.TalkHere()!.FestivalGifts);
            StateCheck.Run(Data, sim.State);

            (sim.State.Ngay, sim.State.BuocTrongNgay) = (DayOf(festival), StepAt(18));
            Assert.All(Data.NgayHoi[festival].Gop, gift => Assert.Contains(sim.Festival!.Things, t => t.Def.Gop == gift.Id));
        }
    }

    [Fact]
    public void Gifts_need_the_host_and_enough_goods()
    {
        Simulation sim = Village(Moon, 0);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveToFestival("banh_deo")));   // chưa đứng trước ai
        Meet(sim, "chu_kha");
        Assert.Empty(sim.TalkHere()!.FestivalGifts);
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new GiveToFestival("banh_deo")));
        Meet(sim, Host);
        Fill(sim, ("gao", 5), ("trung", 4));
        sim.State.Xu = 119;
        Assert.Equal(Result.THIEU_VAT_LIEU, sim.Execute(new GiveToFestival("banh_deo")));
        Assert.Equal(Result.THIEU_XU, sim.Execute(new GiveToFestival("day_den")));
        Assert.Equal((5, 4, 119), (sim.InStock("gao"), sim.InStock("trung"), sim.State.Xu));
        Assert.Null(sim.State.GopHoi);
    }

    /// <summary>Bánh chưng gói đêm hội có trước cửa từng nhà, và đồ góp dọn đi để năm sau góp lại.</summary>
    [Fact]
    public void The_morning_after_brings_cakes_and_clears_the_gifts()
    {
        Simulation sim = At(Tet, 22);
        sim.State.GopHoiList.Add(new DaGopHoi("lang_chinh", "cay_quat"));
        int before = sim.State.Total("banh_chung");
        int homes = sim.Region.CongTrinh.Count(c => Data.CongTrinh[c.Loai].ChoNgu || sim.Region.DanLang.Any(v => v.Nha == c.Id));
        Assert.Equal(Result.OK, sim.Execute(new Sleep()));
        Assert.Equal(before + homes, sim.State.Total("banh_chung"));
        Assert.Null(sim.State.GopHoi);
        Assert.Null(sim.Festival);
    }

    [Fact]
    public void Saving_in_the_middle_changes_nothing()
    {
        Simulation sim = At(Moon, 15);
        sim.State.GopHoiList.Add(new DaGopHoi("lang_chinh", "day_den"));
        GameState saved = GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()));
        StateCheck.Run(Data, saved);
        Simulation loaded = new(Data, saved);
        foreach (Simulation s in (Simulation[])[sim, loaded]) s.Wait(StepAt(18) - StepAt(15) + 77);
        Assert.Equal(GameStateJson.ToJson(sim.State), GameStateJson.ToJson(loaded.State));
        Assert.Equal(sim.Festival!.Things, loaded.Festival!.Things);
    }

    /// <summary>Trước hội và trong ngày hội, người làng nói chuyện hội.</summary>
    [Theory, MemberData(nameof(All))]
    public void People_talk_about_the_festival(string festival)
    {
        Simulation eve = Village(festival, -1);
        Meet(eve, Host);
        Assert.Equal(festival, LineOf(Host, eve.TalkHere()!.Lines[0]).Khi?.TruocHoi);
        Simulation day = Village(festival, 0);
        foreach (string person in day.Region.DanLang.Select(v => v.Loai).ToArray())
        {
            Meet(day, person);
            Assert.Equal(festival, LineOf(person, day.TalkHere()!.Lines[0]).Khi?.Hoi);
        }
    }

    [Theory]
    [InlineData("\"mua\": \"xuan\"", "\"mua\": \"mua_mua\"", "[0].mua")]
    [InlineData("\"mua\": \"xuan\", \"ngay\": 8", "\"mua\": \"xuan\", \"ngay\": 15", "[0].ngay")]
    [InlineData("\"tai\": \"dinh_lang\",\n", "\"tai\": \"gieng\",\n", "[0].tai")]
    [InlineData("\"kieu\": \"keo_co\"", "\"kieu\": \"dua_thuyen\"", "[0].buoi[2].kieu")]
    [InlineData("\"tu\": \"13:00\", \"kieu\": \"keo_co\"", "\"tu\": \"10:00\", \"kieu\": \"keo_co\"", "[0].buoi[2].tu")]
    [InlineData("{\"id\": \"trong_hoi\", \"xu\": 400}", "{\"id\": \"trong_hoi\"}", "[0].gop[2]")]
    [InlineData("\"o\": [0, 5], \"gop\": \"trong_hoi\"", "\"o\": [0, 5], \"gop\": \"co_hoi\"", "[0].gop[2]")]
    public void Bad_data_is_reported(string find, string replace, string key)
    {
        const string file = "data/ngay_hoi.json";
        Dictionary<string, string> files = RealData.Files();
        files[file] = files[file].ReplaceLineEndings("\n");
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        Assert.Contains(Assert.Throws<DataException>(() => GameData.Load(files)).Errors, e => e.File == file && e.Key == key);
    }

    // ---- Dựng làng ----

    private static int DayOf(string festival) =>
        Data.ThoiTiet.CacMua.ToList().IndexOf(Data.NgayHoi[festival].Mua!) * Data.ThoiTiet.SoNgayMotMua + Data.NgayHoi[festival].Ngay!.Value;

    private static LoiThoai LineOf(string person, string line) => Data.DanLang[person].Loi!.Single(l => l.Id == line);

    private static Simulation At(string festival, int hour) => new(Data, Days.GetOrAdd(festival, id => new(() =>
    {
        Simulation sim = Village(id, 0);
        Dictionary<int, GameState> seen = [];
        foreach (int stop in Hours)
        {
            sim.Wait(StepAt(stop) - sim.State.BuocTrongNgay);
            seen[stop] = sim.Snapshot();
        }
        return seen;
    })).Value[hour].Copy());

    /// <summary>Làng đã có đình, đủ mười hai người, sáng ngày hội cộng thêm chừng này ngày.</summary>
    private static Simulation Village(string festival, int days)
    {
        Simulation sim = Stocked(("go", 150), ("gao", 40), ("ngo", 60), ("rom", 55), ("dau_nanh", 20), ("che", 5), ("trung", 9));
        (sim.State.Xu, sim.State.Ngay) = (2000, DayOf(festival) + days);
        foreach (NenCoSan ruin in Data.BanDo[sim.Region.BanDo].NenHoang)
            sim.Region.NenHoangList.Add(new TienDoNen(ruin.O, Data.NenHoang[ruin.Loai].Lop.Count, 0, 1));
        sim.Map.Refresh();

        LevelThreeTests.Put(sim, "cau_go", new Tile(35, 12));
        Put("dinh_lang", 14, 3);
        Put("quan_nuoc", 29, 9);
        Put("ao_ca", 6, 18);
        Put("bep_lang", 1, 14);
        Put("cho_lang", 20, 25);
        Settle("nha_tranh", 2, 31, "chu_kha", "co_may");
        Settle("nha_tranh", 2, 25, "bac_dien", "chi_tham");
        Settle("nha_tranh", 30, 14, "ong_chai");
        Settle("nha_tranh", 25, 30, "ong_gom", "anh_doan");
        Settle("nha_ngoi_ba_gian", 2, 8, "co_nep", "cu_ti");
        Settle("nha_ngoi_ba_gian", 1, 4, "chi_sen", "thay_khue");
        return sim;

        void Settle(string house, int x, int y, params string[] people)
        {
            TrangThaiCongTrinh home = Put(house, x, y);
            foreach (string person in people) Move(sim, person, home);
        }

        TrangThaiCongTrinh Put(string id, int x, int y) => LevelThreeTests.Put(sim, id, new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0))
            .Where(t => FitsFree(sim, id, t)).MinBy(t => ChoreSystem.Distance(t, new Tile(x, y))));
    }

    /// <summary>Đứng cạnh người này, quay mặt về phía họ.</summary>
    private static void Meet(Simulation sim, string person)
    {
        Tile at = sim.Region.DanLang.Single(v => v.Loai == person).O;
        sim.PutPlayer(at.X, at.Y + 1, Huong.Len);
        if (sim.TalkHere()?.VillagerId == person) return;
        // Hai người chung cửa thì người đứng trước trong danh sách nhận lời trước, nên dời người kia đi.
        foreach (TrangThaiDanLang other in sim.Region.DanLangList.Where(v => v.Loai != person && v.O == at).ToArray()) sim.Region.DanLangList.Remove(other);
        Assert.Equal(person, sim.TalkHere()?.VillagerId);
    }
}
