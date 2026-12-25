using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Chú Kha dọn về và đi theo lịch. Nhà đặt ở (3, 6) có cửa ở (4, 9), lối vào làng (0, 11), cửa kho (18, 10), chỗ nghỉ (30, 9).
/// Mỗi ô mất 24 bước, mỗi giờ trong game 3000 bước.
/// </summary>
public class VillagerTests
{
    private const string House = "nha_tranh", Kha = "chu_kha";
    private static readonly GameData Data = GameData.Load(TestWorld.Files());
    private static readonly Tile Entrance = new(0, 11), HouseDoor = new(4, 9), StorageDoor = new(18, 10), Rest = new(30, 9);

    [Fact]
    public void Household_arrives_the_morning_the_house_is_done()
    {
        Simulation sim = WithHouse();
        sim.Execute(new Sleep());
        Assert.Empty(sim.State.DanLang); // mới dựng xong khung
        sim.DrainEvents();
        sim.Execute(new Sleep());

        TrangThaiDanLang kha = Assert.Single(sim.State.DanLang);
        Assert.Equal((Kha, 5, Entrance, Entrance, 0, true), (kha.Loai, kha.Nha, kha.O, kha.OToi, kha.BuocDi, kha.MoiVe));
        Assert.Equal([new BuildingChanged(5, "xong"), new VillagerArrived(Kha, 5), new DayStarted(3)], sim.DrainEvents());

        // Về thẳng nhà rồi mới đi làm: 6 ô tới cửa nhà, 15 ô tới cửa kho.
        sim.Wait(6 * 24);
        Assert.Equal((HouseDoor, 0, true), (kha.O, kha.BuocDi, kha.MoiVe));
        sim.Wait(1);
        Assert.Equal((1, false), (kha.BuocDi, kha.MoiVe));
        sim.Wait(15 * 24 - 1);
        Assert.Equal((StorageDoor, StorageDoor, 0), (kha.O, kha.OToi, kha.BuocDi));

        sim.Execute(new Sleep());
        Assert.Single(sim.State.DanLang); // không ai về thêm lần nữa
        Assert.DoesNotContain(sim.DrainEvents(), e => e is VillagerArrived);
        Assert.Equal((HouseDoor, false), (kha.O, kha.MoiVe));
    }

    [Fact]
    public void Whole_day_follows_the_schedule()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.Execute(new Sleep()); // từ hôm sau mới là ngày thường
        WaitUntil(sim, 10, 59);
        Assert.Equal(StorageDoor, kha.O);
        sim.Wait(50);              // 11:00, bước chân đi nghỉ
        Assert.Equal((StorageDoor, 1), (kha.O, kha.BuocDi));
        WaitUntil(sim, 12, 59);
        Assert.Equal(Rest, kha.O);
        WaitUntil(sim, 16, 59);
        Assert.Equal(StorageDoor, kha.O);
        WaitUntil(sim, 19, 59);
        Assert.Equal((Rest, false), (kha.O, sim.IsHome(kha)));
        WaitUntil(sim, 20, 5);
        Assert.False(sim.IsHome(kha)); // đang trên đường về
        WaitUntil(sim, 24, 0);
        Assert.Equal((HouseDoor, true), (kha.O, sim.IsHome(kha)));
        sim.Wait(500);
        Assert.Equal((HouseDoor, true), (kha.O, sim.IsHome(kha)));

        sim.Execute(new Sleep());
        Assert.Equal((HouseDoor, false), (kha.O, sim.IsHome(kha))); // sáng ra là đi làm
    }

    [Fact]
    public void Moved_house_is_where_the_villager_goes_in_the_evening()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        WaitUntil(sim, 12, 0);
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(5, new Tile(3, 18))));
        WaitUntil(sim, 24, 0);
        Assert.Equal((new Tile(4, 21), true), (kha.O, sim.IsHome(kha)));

        // Đang ở trong nhà mà nhà dời đi, kể cả chồng lên cửa cũ, thì người đi theo nhà.
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(5, new Tile(3, 19))));
        Assert.Equal((new Tile(4, 22), new Tile(4, 22), true), (kha.O, kha.OToi, sim.IsHome(kha)));
    }

    [Fact]
    public void House_moved_on_the_first_morning_changes_the_way_home()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        sim.Wait(3 * 24 + 5);
        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(5, new Tile(3, 18))));
        sim.Wait(24);
        Assert.True(kha.MoiVe);
        sim.Wait(20 * 24);
        Assert.False(kha.MoiVe);
    }

    [Fact]
    public void Buildings_may_not_land_on_a_villager_or_the_next_step()
    {
        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        VillagerSystem.PutAt(kha, new Tile(10, 20));
        Assert.Equal(Result.VUONG, sim.Check(new MoveBuilding(5, new Tile(10, 19))));
        Assert.Equal(Result.VUONG, sim.Check(new MoveBuilding(5, new Tile(7, 19))));
        Assert.Equal(Result.OK, sim.Check(new MoveBuilding(5, new Tile(6, 19))));
        sim.Wait(1); // về nhà ở phía tây bắc: đang đứng ở (10, 20), sắp bước lên (10, 19)
        Assert.Equal((new Tile(10, 20), new Tile(10, 19)), (kha.O, kha.OToi));
        Assert.Equal(Result.VUONG, sim.Check(new MoveBuilding(5, new Tile(9, 17))));
    }

    [Fact]
    public void Shortest_way_prefers_up_then_right_then_down_then_left()
    {
        Assert.Equal([new Tile(5, 4), new Tile(6, 5), new Tile(5, 6), new Tile(4, 5)], Paths.Neighbors(new Tile(5, 5)));

        Simulation sim = WithKha();
        TrangThaiDanLang kha = sim.State.DanLang[0];
        Assert.Equal((Entrance, HouseDoor), (kha.O, HouseDoor));
        List<Tile> way = [];
        while (kha.MoiVe)
        {
            sim.Wait(24);
            way.Add(kha.O);
            if (kha.O == HouseDoor) break;
        }
        Assert.Equal([new(0, 10), new(0, 9), new(1, 9), new(2, 9), new(3, 9), new(4, 9)], way);
    }

    [Fact]
    public void Each_house_takes_one_household_and_each_person_comes_once()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files["data/dan_lang/a_binh.json"] = files["data/dan_lang/chu_kha.json"].Replace("chu_kha", "bac_binh");
        Simulation sim = Simulation.NewGame(GameData.Load(files));
        foreach (int y in (int[])[2, 6, 13]) sim.State.CongTrinhList.Add(new TrangThaiCongTrinh(sim.State.IdKe++, House, new Tile(3, y), 1));
        sim.Execute(new Sleep());
        Assert.Equal([("bac_binh", 5), (Kha, 6)], sim.State.DanLang.Select(v => (v.Loai, v.Nha))); // theo id, căn thứ ba chờ
        Assert.Equal(2, sim.DrainEvents().Count(e => e is VillagerArrived));
        sim.Execute(new Sleep());
        Assert.Equal(2, sim.State.DanLang.Count);
    }

    private static Simulation WithHouse()
    {
        Simulation sim = Simulation.NewGame(Data);
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        (stock["go"], stock["rom"]) = (60, 40);
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding(House, new Tile(3, 6))));
        return sim;
    }

    /// <summary>06:00 ngày 3, Chú Kha vừa tới lối vào làng.</summary>
    private static Simulation WithKha()
    {
        Simulation sim = WithHouse();
        for (int i = 0; i < 2; i++) sim.Execute(new Sleep());
        return sim;
    }

    private static void WaitUntil(Simulation sim, int hour, int minute)
    {
        int step = (hour * 60 + minute - Data.CanBang.GioDay.Minutes) * Data.CanBang.BuocMoiPhutGame;
        Assert.True(step >= sim.State.BuocTrongNgay);
        sim.Wait(step - sim.State.BuocTrongNgay);
    }
}
