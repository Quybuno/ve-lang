using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

public class TimeTests
{
    private const int StepsPerDay = 54000;
    private static readonly GameData Data = GameData.Load(RealData.Files());

    [Fact]
    public void Day_lasts_exactly_54000_steps_then_clock_stops()
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.Equal((1, 0, "06:00"), Clock(sim));
        Run(sim, StepsPerDay - 1);
        Assert.Equal((1, StepsPerDay - 1, "23:59"), Clock(sim));
        Run(sim, 1);
        Assert.Equal((1, StepsPerDay, "24:00"), Clock(sim));
        Run(sim, 1000);
        Assert.Equal((1, StepsPerDay, "24:00"), Clock(sim));
        Assert.Empty(sim.DrainEvents());
    }

    [Theory]
    [InlineData(49, "06:00")]
    [InlineData(50, "06:01")]
    [InlineData(3000, "07:00")]
    [InlineData(33000, "17:00")]
    public void Fifty_steps_make_one_game_minute(int steps, string time)
    {
        Simulation sim = Simulation.NewGame(Data);
        Run(sim, steps);
        Assert.Equal((1, steps, time), Clock(sim));
    }

    [Fact]
    public void Player_still_walks_after_midnight()
    {
        Simulation sim = Simulation.NewGame(Data);
        Run(sim, StepsPerDay);
        for (int i = 0; i < 60; i++) sim.Step(new MoveInput(1, 0));
        Assert.Equal(14.5, sim.State.NguoiChoi.X, 9);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(12345)]
    [InlineData(StepsPerDay - 1)]
    [InlineData(StepsPerDay)]
    [InlineData(StepsPerDay + 500)]
    public void Sleeping_at_any_time_wakes_at_six_next_day_at_own_door(int steps)
    {
        Simulation sim = Simulation.NewGame(Data);
        for (int i = 0; i < steps; i++) sim.Step(new MoveInput(1, 0));
        Assert.Equal(Result.OK, sim.Execute(new Sleep()));
        Assert.Equal((2, 0, "06:00"), Clock(sim));
        Assert.Equal((10.5, 10.5), (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y));
        Assert.Equal([new DayStarted(2)], sim.DrainEvents());
        Assert.Empty(sim.DrainEvents());
    }

    [Fact]
    public void Days_follow_one_another()
    {
        Simulation sim = Simulation.NewGame(Data);
        for (int i = 0; i < 5; i++) sim.Execute(new Sleep());
        Assert.Equal((6, 0, "06:00"), Clock(sim));
        Assert.Equal([2, 3, 4, 5, 6], sim.DrainEvents().Cast<DayStarted>().Select(e => e.Day));
    }

    [Theory]
    [InlineData(10, 10, Huong.Xuong)] // đứng ngay ô cửa
    [InlineData(10, 10, Huong.Len)]
    [InlineData(9, 10, Huong.Phai)]   // ô cửa ở trước mặt
    [InlineData(10, 11, Huong.Len)]
    public void Interact_at_own_door_sleeps(int x, int y, Huong facing)
    {
        Simulation sim = StandingOn(x, y, facing);
        Assert.Equal(new Hint("ngu", new Tile(10, 10)), sim.PeekInteract());
        Assert.Equal(Result.OK, sim.Check(new Interact()));
        Assert.Equal((1, 0, "06:00"), Clock(sim)); // hỏi thử không đổi gì
        Assert.Equal(Result.OK, sim.Execute(new Interact()));
        Assert.Equal((2, 0, "06:00"), Clock(sim));
    }

    [Theory]
    [InlineData(9, 10, Huong.Trai)]   // quay lưng lại cửa
    [InlineData(18, 10, Huong.Xuong)] // cửa kho
    [InlineData(0, 12, Huong.Trai)]   // trước mặt là ngoài bản đồ
    public void Interact_elsewhere_does_nothing(int x, int y, Huong facing)
    {
        Simulation sim = StandingOn(x, y, facing);
        Assert.Null(sim.PeekInteract());
        Assert.Equal(Result.KHONG_CO_GI, sim.Check(new Interact()));
        Assert.Equal(Result.KHONG_CO_GI, sim.Execute(new Interact()));
        Assert.Equal((1, 0, "06:00"), Clock(sim));
        Assert.Empty(sim.DrainEvents());
    }

    private static (int, int, string) Clock(Simulation sim) =>
        (sim.State.Ngay, sim.State.BuocTrongNgay, Data.CanBang.TimeAt(sim.State.BuocTrongNgay).ToString());

    private static void Run(Simulation sim, int steps)
    {
        for (int i = 0; i < steps; i++) sim.Step(default);
    }

    private static Simulation StandingOn(int x, int y, Huong facing)
    {
        Simulation sim = Simulation.NewGame(Data);
        (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y) = (x + 0.5, y + 0.5);
        sim.State.NguoiChoi.Huong = facing;
        return sim;
    }
}
