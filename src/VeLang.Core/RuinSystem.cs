using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một nền nhà hoang chưa dọn xong: nằm ở đâu, đang tới lớp nào.</summary>
/// <param name="O">Ô trên trái của nền.</param>
/// <param name="DoCu">Món đồ cũ nằm dưới cùng.</param>
/// <param name="Lop">Số lớp đã dọn xong, cũng là chỉ số của lớp đang lộ ra.</param>
/// <param name="Nhat">Số nhát đã làm trên lớp đang lộ ra.</param>
public sealed record Ruin(NenHoang Def, Tile O, string DoCu, int Lop, int Nhat)
{
    public LopNen Layer => Def.Lop[Lop];

    /// <summary>Số nhát còn lại của lớp đang lộ ra, ít nhất là một.</summary>
    public int HitsLeft => Math.Max(1, Layer.Nhat - Nhat);
}

/// <summary>Dọn nền nhà hoang từng nhát, từng lớp. Mục 4 của MILESTONE_2_PLAN.md.</summary>
internal sealed class RuinSystem(GameState game, TrangThaiVung state, VillageMap map, MovementSystem movement, StorageSystem storage, List<IGameEvent> events)
{
    public bool CanDig(Tile t) => map.RuinOn(t) is { } ruin && !IsResting(ruin);

    /// <summary>Hôm nay đã dọn xong một lớp ở đây, lớp dưới phải chờ qua đêm.</summary>
    public bool IsResting(Tile t) => map.RuinOn(t) is { } ruin && IsResting(ruin);

    /// <summary>Thêm một nhát. Đủ nhát thì vật liệu của lớp rơi dưới chân người dọn, hết lớp cuối thì lộ món đồ cũ.</summary>
    public void Dig(Tile t)
    {
        Ruin ruin = map.RuinOn(t)!;
        bool layerDone = ruin.HitsLeft == 1;
        state.NenHoangList.RemoveAll(n => n.O == ruin.O);
        state.NenHoangList.Add(layerDone ? new TienDoNen(ruin.O, ruin.Lop + 1, 0, game.Ngay) : new TienDoNen(ruin.O, ruin.Lop, ruin.Nhat + 1, NgayXongLop: 0));
        map.Refresh();
        if (!layerDone) return;

        bool allDone = ruin.Lop + 1 == ruin.Def.Lop.Count;
        storage.Drop(ruin.Layer.Ra, movement.StandingTile());
        if (allDone) storage.Drop(new Dictionary<string, int> { [ruin.DoCu] = 1 }, movement.StandingTile());
        events.Add(new RuinLayerCleared(ruin.O, ruin.Lop, allDone ? ruin.DoCu : null));
    }

    private bool IsResting(Ruin ruin) => IsResting(ruin, game, state);

    public static bool IsResting(Ruin ruin, GameState game, TrangThaiVung state) =>
        ruin.Def.QuaDem && state.NenHoangList.Exists(n => n.O == ruin.O && n.NgayXongLop == game.Ngay);
}
