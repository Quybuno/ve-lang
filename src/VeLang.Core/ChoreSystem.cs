using VeLang.Data;

namespace VeLang.Core;

/// <summary>Dáng của một người dân đang đứng yên.</summary>
/// <param name="Kind">Động tác, ví dụ <c>deo_go</c>; đang nói chuyện thì là <see cref="RuleIds.TanGau"/>.</param>
/// <param name="Toward">Ô đang quay mặt về.</param>
/// <param name="Seated">Đang ngồi ghế.</param>
public readonly record struct Pose(string Kind, Tile Toward, bool Seated = false);

/// <summary>
/// Việc vặt lúc rảnh trong giờ làm và chỗ ngồi khi tối tụ họp. Chỉ để nhìn: không sinh hàng, không giữ trạng thái riêng, chỗ đứng
/// suy từ ngày và giờ nên lưu rồi nạp vẫn như cũ.
/// </summary>
internal sealed class ChoreSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, StorageSystem storage, AnimalSystem animals)
{
    /// <summary>Chỉ ghé nói chuyện với người đứng gần chỗ mình làm, để có việc thật thì về kịp.</summary>
    private const int NearbyTiles = 6;

    /// <summary>Tối ngồi cách nhau trong chừng này ô thì nghe được nhau.</summary>
    private const int TalkingTiles = 4;

    /// <summary>Lúc này rảnh thì đứng ở đâu, làm gì. Null nếu người này không có việc vặt nào làm được.</summary>
    public (Tile Place, Pose Pose)? ChoreFor(TrangThaiDanLang v)
    {
        IReadOnlyList<ViecVat> chores = data.DanLang[v.Loai].ViecVat ?? [];
        int turn = game.BuocTrongNgay / (int)(data.CanBang.DanLang.GiayViecVat * data.CanBang.BuocMoiGiay);
        for (int i = 0; i < chores.Count; i++)
        {
            ViecVat chore = chores[(turn + i) % chores.Count];
            if (chore.Gan == RuleIds.GanNguoi)
            {
                if (Neighbor(v) is { } friend && Beside(friend.O, v.O) is { } side) return (side, new Pose(RuleIds.TanGau, friend.O));
            }
            else if (chore.Gan == RuleIds.GanRuong)
            {
                if (FieldEdge(turn) is var (edge, crop)) return (edge, new Pose(chore.Dang, crop));
            }
            else if (Anchor(chore.Gan) is { } anchor && Spot(v, anchor, turn) is { } spot) return (spot, new Pose(chore.Dang, anchor));
        }
        return null;
    }

    /// <summary>Mỗi người một chỗ quanh nơi nghỉ của làng, cách nhau một ô, người ở làng lâu nhất ngồi giữa.</summary>
    public Tile GatheringSeat(TrangThaiDanLang v)
    {
        Tile center = data.BanDo[state.BanDo].DiemNghi;
        Tile[] seats = [.. Around(center, 4).Where(t => (t.X + t.Y - center.X - center.Y) % 2 == 0 && IsFree(t))
            .OrderBy(t => Math.Abs(t.X - center.X) + 2 * Math.Abs(t.Y - center.Y)).ThenBy(t => t.Y).ThenBy(t => t.X)];
        int index = state.DanLangList.IndexOf(v);
        return index < seats.Length ? seats[index] : center;
    }

    /// <summary>Đang ngồi tụ họp mà có người ngồi gần thì hai người nói chuyện.</summary>
    public Pose? Chatting(TrangThaiDanLang v) => state.DanLangList
        .Where(o => o != v && o.O == o.OToi && o.O == GatheringSeat(o) && Distance(o.O, v.O) <= TalkingTiles)
        .OrderBy(o => Distance(o.O, v.O)).Select(o => (Pose?)new Pose(RuleIds.TanGau, o.O, Seated: true)).FirstOrDefault();

    /// <summary>Nơi làm việc vặt; id này là loại nơi, không phải công trình cụ thể.</summary>
    private Tile? Anchor(string place) => place == RuleIds.GanKho ? storage.FirstDoor() : animals.CoopDoors().Select(t => (Tile?)t).FirstOrDefault();

    /// <summary>Lượt nào cũng sang một ô khác lượt trước. Thứ tự các ô xáo lại mỗi ngày.</summary>
    private Tile? Spot(TrangThaiDanLang v, Tile anchor, int turn)
    {
        int who = Dice.NumberOf(v.Loai);
        Tile[] spots = [.. Around(anchor, data.CanBang.DanLang.TamViecVat).Where(t => t != anchor && IsFree(t)).OrderBy(t => Dice.Roll(game.Ngay, who, t.X, t.Y))];
        return spots.Length == 0 ? null : spots[turn % spots.Length];
    }

    /// <summary>Một chỗ trên bờ, sát một cây đang lớn. Mỗi lượt sang một chỗ khác.</summary>
    private (Tile Edge, Tile Crop)? FieldEdge(int turn)
    {
        (Tile, Tile)[] edges = [.. from crop in state.RuongList
                                   where crop.Lon < data.Cay[crop.Cay].SoDemChin
                                   from t in Paths.Neighbors(crop.O)
                                   where IsFree(t)
                                   orderby Dice.Roll(game.Ngay, t.X, t.Y)
                                   select (t, crop.O)];
        return edges.Length == 0 ? null : edges[turn % edges.Length];
    }

    private TrangThaiDanLang? Neighbor(TrangThaiDanLang v) =>
        state.DanLangList.Find(o => o != v && !o.MoiVe && o.O == o.OToi && o.Viec == null && Distance(o.O, v.O) <= NearbyTiles);

    private Tile? Beside(Tile friend, Tile from)
    {
        Tile[] sides = [.. Paths.Neighbors(friend).Where(IsFree)];
        return sides.Contains(from) ? from : sides.Length == 0 ? null : sides.MinBy(t => Distance(t, from));
    }

    /// <summary>Không đứng lên cây trồng, bụi cỏ hay đống hàng.</summary>
    private bool IsFree(Tile t) =>
        map.Contains(t) && map.IsWalkable(t) && !map.GroundAt(t).Gieo && map.ResourceAt(t) == null && !state.DongList.Exists(d => d.O == t);

    private static IEnumerable<Tile> Around(Tile center, int range) =>
        new TileSize(2 * range + 1, 2 * range + 1).TilesFrom(new Tile(center.X - range, center.Y - range));

    private static int Distance(Tile a, Tile b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
