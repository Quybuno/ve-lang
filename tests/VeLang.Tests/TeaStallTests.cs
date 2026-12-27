using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Tests;

/// <summary>Đợt một của Mốc 4 trên dữ liệu thật: vụ thu, quán nước, anh Đoàn.</summary>
public class TeaStallTests
{
    private const string Stall = "quan_nuoc", House = "nha_tranh", Doan = "anh_doan";
    private static readonly GameData Data = GameData.Load(RealData.Files());

    [Fact]
    public void Everyone_rests_and_gathers_in_front_of_the_finished_stall_and_follows_it()
    {
        Simulation sim = Village(House, "chuong_ga", House, "kho_thoc");
        SleepUntil(sim, () => sim.State.DanLang.Count == 3 && sim.Level == 2);
        Tile[] atTheBanyan = Seats(sim, 12);
        Build(sim, Stall);
        Assert.Equal(atTheBanyan, Seats(sim, 12));                    // đang dựng dở thì vẫn ở gốc đa
        SleepUntil(sim, () => !sim.IsRaining);

        foreach (int hour in (int[])[12, 18]) AssertInFrontOf(sim, hour);

        SleepUntil(sim, () => !sim.IsRaining);
        TrangThaiCongTrinh stall = StallIn(sim);
        Tile before = stall.O;
        Assert.Contains(Data.BanDo["lang_cu"].KichThuoc.TilesFrom(new Tile(0, 0)).Reverse(), t => sim.Execute(new MoveBuilding(stall.Id, t)) == Result.OK);
        Assert.NotEqual(before, StallIn(sim).O);
        AssertInFrontOf(sim, 12);
    }

    [Fact]
    public void Doan_waits_for_the_common_storage_and_lets_the_others_come_first()
    {
        Simulation without = Village(House, "chuong_ga", House, "kho_thoc", House, House);
        SleepUntil(without, () => without.State.DanLang.Count == 4);
        SleepDays(without, 2);
        Assert.DoesNotContain(without.State.DanLang, v => v.Loai == Doan);   // còn một nhà trống mà chưa có kho chung

        Simulation sim = Village(House, "chuong_ga", House, "kho_thoc");
        SleepUntil(sim, () => sim.State.DanLang.Count == 3 && sim.Level == 2);
        foreach (string id in (string[])["kho_chung", House, House]) Build(sim, id);
        SleepUntil(sim, () => sim.State.DanLang.Count == 5);
        Assert.Equal(["ba_to", "chu_kha", "co_may", "bac_dien", Doan], sim.State.DanLang.Select(v => v.Loai));
        StateCheck.Run(Data, sim.State);
        Assert.Equal(GameStateJson.ToJson(sim.Snapshot()), GameStateJson.ToJson(new Simulation(Data, GameStateJson.FromJson(GameStateJson.ToJson(sim.Snapshot()))).Snapshot()));
    }

    /// <summary>Ngày 27 là chuyến thuyền cuối mùa hạ, ngày 29 là ngày đầu mùa thu.</summary>
    [Fact]
    public void Autumn_starts_on_day_29_with_seeds_already_on_the_last_boat()
    {
        string[] autumn = [.. Data.Cay.Values.Where(c => c.Mua.Contains("thu")).Select(c => c.Hat).Order()];
        Assert.Equal(["day_khoai", "hat_bi_do", "hat_lac", "ma_lua"], autumn);
        Simulation sim = Simulation.NewGame(Data);
        List<string> onSale = [];
        while (sim.Season != "thu")
        {
            if (sim.State.Ngay == 27) onSale = [.. Data.Cay.Values.Where(new CalendarSystem(Data, sim.State).IsSeedOnSale).Select(c => c.Hat).Order()];
            sim.Execute(new Sleep());
        }
        Assert.Equal(29, sim.State.Ngay);
        Assert.Equal(autumn, onSale);
    }

    /// <summary>Gieo bí ngay đầu mùa và tưới đủ thì hái được ba lứa.</summary>
    [Fact]
    public void Early_pumpkins_bear_three_times()
    {
        Cay pumpkin = Data.Cay["bi_do"];
        int pickings = 0, left = pumpkin.SoDemChin;
        for (int night = 1; night < Data.ThoiTiet.SoNgayMotMua; night++)
            if (--left == 0) (pickings, left) = (pickings + 1, pumpkin.MocLaiSau!.Value);
        Assert.Equal(3, pickings);
    }

    private static void AssertInFrontOf(Simulation sim, int hour)
    {
        Tile[] seats = Seats(sim, hour);
        Tile door = DoorOf(sim);
        Assert.Equal(seats.Length, seats.Distinct().Count());
        Assert.All(seats, s => Assert.InRange(Math.Max(Math.Abs(s.X - door.X), Math.Abs(s.Y - door.Y)), 0, 4));
        Assert.All(sim.State.DanLang, v => Assert.True(sim.PoseOf(v)!.Value.Seated, v.Loai));
    }

    /// <summary>Chạy tới giờ này rồi xem mọi người đang ở đâu.</summary>
    private static Tile[] Seats(Simulation sim, int hour)
    {
        while (sim.State.BuocTrongNgay < (hour - 6) * 60 * Data.CanBang.BuocMoiPhutGame) sim.Step(default);
        return [.. sim.State.DanLang.Select(v => v.O)];
    }

    private static TrangThaiCongTrinh StallIn(Simulation sim) => sim.State.CongTrinh.Single(c => c.Loai == Stall);

    private static Tile DoorOf(Simulation sim) => Data.CongTrinh[Stall].DoorAt(StallIn(sim).O);

    private static Simulation Village(params string[] buildings)
    {
        Simulation sim = Simulation.NewGame(Data);
        foreach (string id in buildings) Build(sim, id);
        return sim;
    }

    private static void Build(Simulation sim, string id)
    {
        OrderedDictionary<string, int> stock = sim.State.CongTrinh[1].TonKho!;
        (stock["go"], stock["rom"], stock["da"]) = (150, 80, 60);
        Assert.Contains(Data.BanDo["lang_cu"].KichThuoc.TilesFrom(new Tile(0, 0)), t => sim.Execute(new PlaceBuilding(id, t)) == Result.OK);
    }

    private static void SleepUntil(Simulation sim, Func<bool> ready)
    {
        for (int i = 0; i < 10; i++)
        {
            sim.Execute(new Sleep());
            if (ready()) return;
        }
        Assert.Fail("Chờ mười ngày mà chưa thấy.");
    }

    private static void SleepDays(Simulation sim, int days)
    {
        for (int i = 0; i < days; i++) sim.Execute(new Sleep());
    }
}
