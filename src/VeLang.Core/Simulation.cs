using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cửa vào duy nhất của lõi, mục 2.4 của MILESTONE_1_PLAN.md. Các hàm khác thêm dần theo đầu việc.</summary>
public interface ISimulation
{
    /// <summary>Presentation chỉ đọc.</summary>
    GameState State { get; }

    /// <summary>Nền, tài nguyên và chỗ đi được ở thời điểm hiện tại.</summary>
    VillageMap Map { get; }

    /// <summary>Gọi đúng <c>buoc_moi_giay</c> lần mỗi giây thật.</summary>
    void Step(MoveInput move);
}

/// <summary>Mỗi trục là -1, 0 hoặc 1.</summary>
public readonly record struct MoveInput(int Dx, int Dy);

public sealed class Simulation : ISimulation
{
    private readonly MovementSystem _movement;

    internal Simulation(GameData data, GameState state)
    {
        State = state;
        Map = new VillageMap(data, state);
        _movement = new MovementSystem(data, state, Map);
    }

    public GameState State { get; }
    public VillageMap Map { get; }

    /// <summary>Ván mới trên bản đồ đầu tiên có chỗ ngủ, người chơi đứng ở ô cửa nhà mình.</summary>
    public static Simulation NewGame(GameData data)
    {
        BanDo map = data.BanDo.Values.First(data.HasBed);
        CongTrinhCoSan home = map.CongTrinh.First(c => data.CongTrinh[c.Loai].ChoNgu);
        Tile door = data.CongTrinh[home.Loai].DoorAt(home.O);

        GameState state = new(map.LangId, map.VungId, map.Id, new TrangThaiNguoiChoi(door.X + 0.5, door.Y + 0.5));
        foreach (CongTrinhCoSan c in map.CongTrinh)
            state.CongTrinhList.Add(new TrangThaiCongTrinh(state.IdKe++, c.Loai, c.O, data.CongTrinh[c.Loai].SoDem));
        return new Simulation(data, state);
    }

    public void Step(MoveInput move) => _movement.Step(move);

    internal IEnumerable<Tile> PlayerTiles() => _movement.TouchedTiles();
}
