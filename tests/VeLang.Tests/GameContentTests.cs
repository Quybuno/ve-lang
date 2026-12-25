using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Dữ liệu người chơi sẽ gặp: nạp được, và giữ đúng ý đồ ở mục 3 của MILESTONE_2_PLAN.md.</summary>
public class GameContentTests
{
    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly BanDo Village = Data.BanDo["lang_cu"], Riverside = Data.BanDo["bai_song"];

    [Fact]
    public void Every_file_loads_and_every_word_is_there()
    {
        DisplayData display = DisplayData.Load(RealData.Files(), Data);
        Assert.Equal("Nhà tranh", display.Chu["cong_trinh.nha_tranh"]);
        Simulation sim = Simulation.NewGame(Data);
        StateCheck.Run(Data, sim.State);
        Assert.Equal(["lang_cu", "bai_song"], sim.State.Vung.Select(v => v.VungId));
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
        Assert.True(Data.Thuyen.NgayGhe["xuan"][0] <= 3);
        Assert.NotNull(Riverside.BenDo);
    }

    /// <summary>Mua của thuyền rồi bán lại cho thuyền thì không được lời, nếu không ai cũng chỉ đứng ở bến.</summary>
    [Fact]
    public void Nothing_can_be_resold_to_the_boat_for_profit() =>
        Assert.All(Data.Thuyen.Ban, b => Assert.True(!Data.Thuyen.ThuMua.TryGetValue(b.Key, out int price) || price < b.Value));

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

    /// <summary>Kho nhỏ có sẵn phải chứa nổi vật liệu của từng công trình, kể cả khi chưa có kho nào khác.</summary>
    [Fact]
    public void First_storage_can_hold_the_cost_of_every_building() =>
        Assert.All(Data.CanBang.DungDuoc, id => Assert.True(Data.CongTrinh[id].ChiPhi.Values.Sum() <= Data.CongTrinh["kho_nho"].Kho!.SucChua, id));

    /// <summary>Mục 3 của kế hoạch: hai hộ và kho thóc thì thành Xóm có khói bếp, và khi đó mới dựng được kho chung.</summary>
    [Fact]
    public void Level_two_opens_the_common_storage()
    {
        Assert.Equal(("xom_co_khoi_bep", 2), (Data.CapLang[1].Id, Data.CapLang[1].HoMoi));
        Assert.Equal(["kho_chung"], Data.CanBang.DungDuoc.Where(id => Data.CongTrinh[id].CapLang == 2));
    }

    /// <summary>Tổng mọi thứ lấy được từ tài nguyên của một vùng.</summary>
    private static Dictionary<string, int> Around(BanDo map) =>
        Data.TaiNguyen.Values.SelectMany(r => r.Ra.Select(g => (g.Key, Amount: g.Value * Count(map, r.KyHieu))))
            .GroupBy(g => g.Key).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

    private static int Count(BanDo map, char symbol) => map.Nen.Sum(row => row.Count(c => c == symbol));
}
