using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

public class MovementTests
{
    private static readonly GameData Data = GameData.Load(TestWorld.Files());

    [Fact]
    public void New_game_starts_at_own_door()
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.Equal((10.5, 10.5), Position(sim));
        Assert.Equal([1, 2, 3], sim.State.CongTrinh.Select(c => c.Id));
        Assert.Equal(("lang_chinh", "lang_cu", "lang_cu_m1"), (sim.State.LangId, sim.State.VungId, sim.State.BanDo));
    }

    [Theory]
    [InlineData("lũy tre", 5, 2, 0, -1, 5.5, 2.2)]
    [InlineData("sông", 35, 12, 1, 0, 35.7, 12.5)]
    [InlineData("cây gỗ từ dưới", 13, 4, 0, -1, 13.5, 4.2)]
    [InlineData("cây gỗ từ trái", 12, 3, 1, 0, 12.7, 3.5)]
    [InlineData("cây đa", 30, 9, 0, -1, 30.5, 9.2)]
    [InlineData("nhà từ dưới", 10, 10, 0, -1, 10.5, 10.2)]
    [InlineData("nhà từ trên", 10, 6, 0, 1, 10.5, 6.8)]
    [InlineData("nhà từ trái", 8, 8, 1, 0, 8.7, 8.5)]
    [InlineData("nhà từ phải", 13, 8, -1, 0, 13.3, 8.5)]
    [InlineData("mép trái bản đồ", 0, 12, -1, 0, 0.3, 12.5)]
    [InlineData("mép dưới bản đồ", 5, 23, 0, 1, 5.5, 23.8)]
    public void Stops_flush_against_obstacle(string what, int x, int y, int dx, int dy, double endX, double endY)
    {
        Simulation sim = StandingOn(x, y);
        Walk(sim, dx, dy, 60);
        Assert.True(Math.Abs(sim.State.NguoiChoi.X - endX) < 1e-9 && Math.Abs(sim.State.NguoiChoi.Y - endY) < 1e-9,
            $"{what}: dừng ở {Position(sim)}");
    }

    [Theory]
    [InlineData(20, 14, 1)] // cỏ tranh
    [InlineData(12, 14, 1)] // ruộng
    public void Walks_over_passable_tiles_at_full_speed(int x, int y, int dx)
    {
        Simulation sim = StandingOn(x, y);
        Walk(sim, dx, 0, 60);
        Assert.Equal(x + 0.5 + 4 * dx, sim.State.NguoiChoi.X, 9);
    }

    [Fact]
    public void Diagonal_is_not_faster()
    {
        Simulation sim = StandingOn(5, 13);
        Walk(sim, 1, 1, 60);
        (double x, double y) = Position(sim);
        Assert.Equal(4, Math.Sqrt(Math.Pow(x - 5.5, 2) + Math.Pow(y - 13.5, 2)), 9);
    }

    [Theory]
    [InlineData(1, 2, 1, -1)]   // dọc lũy tre, sang phải
    [InlineData(30, 2, -1, -1)] // dọc lũy tre, sang trái
    [InlineData(1, 23, 1, 1)]   // dọc mép dưới bản đồ
    [InlineData(35, 12, 1, 1)]  // dọc sông, xuống dưới
    [InlineData(35, 20, 1, -1)] // dọc sông, lên trên
    public void Slides_along_wall_without_slowing(int x, int y, int dx, int dy)
    {
        Simulation blocked = StandingOn(x, y);
        Walk(blocked, dx, dy, 120);
        double moved = Math.Max(Math.Abs(blocked.State.NguoiChoi.X - x - 0.5), Math.Abs(blocked.State.NguoiChoi.Y - y - 0.5));
        Assert.Equal(8 / Math.Sqrt(2), moved, 9);
    }

    [Theory]
    [InlineData(14, 4, 0, -1)] // khe đứng giữa hai cây
    [InlineData(14, 2, 0, 1)]
    [InlineData(12, 2, 1, 0)]  // khe ngang giữa lũy tre và cây
    [InlineData(14, 2, -1, 0)]
    public void Fits_through_one_tile_gap(int x, int y, int dx, int dy)
    {
        Simulation sim = StandingOn(x, y);
        Walk(sim, dx, dy, 30);
        Assert.Equal((x + 0.5 + 2 * dx, y + 0.5 + 2 * dy), (Math.Round(sim.State.NguoiChoi.X, 9), Math.Round(sim.State.NguoiChoi.Y, 9)));
    }

    [Fact]
    public void Slips_into_gap_while_sliding_past_it()
    {
        Simulation sim = StandingOn(13, 4); // dưới một cây, khe ở cột 14
        Walk(sim, 1, -1, 60);
        Assert.True(sim.State.NguoiChoi.Y < 3.5, $"Kẹt ở {Position(sim)}");
    }

    [Fact]
    public void Facing_follows_input_even_when_blocked()
    {
        Simulation sim = StandingOn(10, 10);
        Walk(sim, 0, -1, 30);
        Assert.Equal(Huong.Len, sim.State.NguoiChoi.Huong);
        Walk(sim, 1, -1, 1);
        Assert.Equal(Huong.Len, sim.State.NguoiChoi.Huong); // đi chéo giữ hướng cũ
        Walk(sim, 1, 1, 1);
        Assert.Equal(Huong.Phai, sim.State.NguoiChoi.Huong);
        Walk(sim, 0, 0, 1);
        Assert.Equal(Huong.Phai, sim.State.NguoiChoi.Huong);
    }

    /// <summary>Đi bừa 30 phút: không bao giờ chồng lên ô bị chặn, không kẹt, chạy lại cho đúng từng số.</summary>
    [Fact]
    public void Random_walk_never_enters_obstacles_and_is_repeatable()
    {
        Simulation a = Simulation.NewGame(Data), b = Simulation.NewGame(Data);
        Random random = new(1);
        HashSet<Tile> visited = [];
        for (int turn = 0; turn < 3600; turn++)
        {
            MoveInput move = new(random.Next(-1, 2), random.Next(-1, 2));
            for (int i = 0; i < 30; i++)
            {
                a.Step(move);
                b.Step(move);
                foreach (Tile t in a.PlayerTiles())
                {
                    Assert.True(a.Map.IsWalkable(t), $"Chồng lên {t} ở {Position(a)}");
                    visited.Add(t);
                }
            }
            Assert.Equal(Position(a), Position(b));
        }
        Assert.True(visited.Count > 300, $"Chỉ tới được {visited.Count} ô.");
    }

    private static Simulation StandingOn(int x, int y)
    {
        Simulation sim = Simulation.NewGame(Data);
        Assert.True(sim.Map.IsWalkable(new Tile(x, y)));
        (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y) = (x + 0.5, y + 0.5);
        return sim;
    }

    private static void Walk(Simulation sim, int dx, int dy, int steps)
    {
        for (int i = 0; i < steps; i++) sim.Step(new MoveInput(dx, dy));
    }

    private static (double, double) Position(Simulation sim) => (sim.State.NguoiChoi.X, sim.State.NguoiChoi.Y);
}
