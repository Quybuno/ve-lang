using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Hàng rào tre xoay dọc được, và các đoạn nối nhau theo cả hai hướng.</summary>
public class FenceTests
{
    private const string Flat = "hang_rao_tre", Upright = "hang_rao_tre_doc";
    private static readonly GameData Data = GameData.Load(RealData.Files());

    [Fact]
    public void Upright_fences_chain_top_to_bottom_in_either_order()
    {
        (Simulation sim, Tile top) = Ready();
        foreach (int row in (int[])[3, 0, 6]) Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding(Upright, top with { Y = top.Y + row })));

        for (int y = 0; y < 9; y++) Assert.False(sim.Map.IsWalkable(top with { Y = top.Y + y }));
        Assert.True(sim.Map.IsWalkable(top with { X = top.X + 1 }));
        StateCheck.Run(Data, sim.State);
    }

    [Fact]
    public void Placed_fence_turns_when_moved_and_keeps_its_kind_otherwise()
    {
        (Simulation sim, Tile top) = Ready();
        Assert.Equal(Result.OK, sim.Execute(new PlaceBuilding(Flat, top)));
        TrangThaiCongTrinh fence = sim.State.CongTrinh[^1];

        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(fence.Id, top, Turned: true)));
        Assert.Equal(Upright, fence.Loai);
        Assert.True(sim.Map.IsWalkable(top with { X = top.X + 2 }));
        Assert.False(sim.Map.IsWalkable(top with { Y = top.Y + 2 }));

        Assert.Equal(Result.OK, sim.Execute(new MoveBuilding(fence.Id, top with { Y = top.Y + 3 })));
        Assert.Equal(Upright, fence.Loai);
        StateCheck.Run(Data, sim.State);
    }

    /// <summary>Ván mới đủ tre, và ô đầu của một chỗ đủ trống cho ba đoạn dọc.</summary>
    private static (Simulation, Tile) Ready()
    {
        Simulation sim = Simulation.NewGame(Data);
        sim.State.CongTrinh.First(c => c.Ton != null).TonKho!["tre"] = 60;
        Tile top = new TileSize(sim.Map.Cols, sim.Map.Rows).TilesFrom(new Tile(0, 0))
            .First(t => sim.Check(new PlaceBuilding(Flat, t)) == Result.OK
                && ((int[])[0, 3, 6]).All(row => sim.Check(new PlaceBuilding(Upright, t with { Y = t.Y + row })) == Result.OK));
        return (sim, top);
    }
}
