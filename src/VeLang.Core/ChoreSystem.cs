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
internal sealed class ChoreSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, StorageSystem storage, AnimalSystem animals, WorkshopSystem workshops)
{
    /// <summary>Chỉ ghé nói chuyện với người đứng gần chỗ mình làm, để có việc thật thì về kịp.</summary>
    private const int NearbyTiles = 6;

    /// <summary>Tối ngồi cách nhau trong chừng này ô thì nghe được nhau.</summary>
    private const int TalkingTiles = 4;

    /// <summary>Chỉ quen chừng này chỗ trên bờ nước, gần nhà nhất.</summary>
    private const int NearShores = 6;

    private IReadOnlyList<(Tile Bank, Tile Water)> _shores = [];
    private int _shoresFor = -1;

    /// <summary>Các chỗ ngồi quanh nơi tụ họp, tính từ giữa ra, cách nhau một ô, ưu tiên ngồi thành hàng ngang.</summary>
    public static readonly Tile[] SeatsFromCenter = [.. Around(new Tile(0, 0), 4).Where(t => (t.X + t.Y) % 2 == 0)
        .OrderBy(t => Math.Abs(t.X) + 2 * Math.Abs(t.Y)).ThenBy(t => t.Y).ThenBy(t => t.X)];

    /// <summary>Lúc này rảnh thì đứng ở đâu, làm gì. Null nếu người này không có việc vặt nào làm được.</summary>
    public (Tile Place, Pose Pose)? ChoreFor(TrangThaiDanLang v)
    {
        DanLang person = data.DanLang[v.Loai];
        // Việc mình thích thì làm hai lượt liền.
        ViecVat[] chores = [.. (person.ViecVat ?? []).SelectMany(c => c.Dang == person.ThichViec ? (ViecVat[])[c, c] : [c])];
        int turn = game.BuocTrongNgay / (int)(data.CanBang.DanLang.GiayViecVat * data.CanBang.BuocMoiGiay);
        for (int i = 0; i < chores.Length; i++)
        {
            ViecVat chore = chores[(turn + i) % chores.Length];
            if (chore.Gan == RuleIds.GanNguoi)
            {
                if (Neighbor(v) is { } friend && Beside(friend.O, v.O) is { } side) return (side, new Pose(RuleIds.TanGau, friend.O));
            }
            else if (chore.Gan == RuleIds.GanRuong)
            {
                if (FieldEdge(turn) is var (edge, crop)) return (edge, new Pose(chore.Dang, crop));
            }
            else if (chore.Gan == RuleIds.GanNuoc)
            {
                if (Shore(v, turn) is var (bank, water)) return (bank, new Pose(chore.Dang, water));
            }
            else if (Anchor(chore.Gan, v) is { } anchor && Spot(v, anchor, turn) is { } spot) return (spot, new Pose(chore.Dang, anchor));
        }
        return null;
    }

    /// <summary>Giữa chỗ cả làng hay tụ: trước quán, chưa có quán thì nơi nghỉ của làng.</summary>
    public Tile GatheringPlace => TeaStallDoor() ?? data.BanDo[state.BanDo].DiemNghi;

    /// <summary>Mỗi người một chỗ trước quán, chưa có quán thì quanh nơi nghỉ của làng. Người ở làng lâu nhất ngồi giữa.</summary>
    public Tile GatheringSeat(TrangThaiDanLang v)
    {
        Tile center = GatheringPlace;
        int before = state.DanLangList.IndexOf(v);
        foreach (Tile offset in SeatsFromCenter)
            if (new Tile(center.X + offset.X, center.Y + offset.Y) is var seat && IsFree(seat) && before-- == 0) return seat;
        return center;
    }

    /// <summary>Chỗ ngồi giờ nghỉ: có quán thì ra quán như buổi tối, chưa có thì mỗi người một chỗ quen quanh gốc đa.</summary>
    public Tile RestingSeat(TrangThaiDanLang v) =>
        TeaStallDoor() != null ? GatheringSeat(v)
        : data.BanDo[state.BanDo].ChoNghi.TryGetValue(v.Loai, out Tile seat) ? seat : data.BanDo[state.BanDo].DiemNghi;

    /// <summary>Quán đang dựng dở thì chưa tính.</summary>
    private Tile? TeaStallDoor() => state.OfVillage.FirstOrDefault(c => data.CongTrinh[c.Loai] is { TuHop: true } def && def.IsFinished(c.DemDaQua)) is { } stall
        ? data.CongTrinh[stall.Loai].DoorAt(stall.O) : null;

    /// <summary>Đang ngồi tụ họp mà có người ngồi gần thì hai người nói chuyện.</summary>
    public Pose? Chatting(TrangThaiDanLang v) => state.DanLangList
        .Where(o => o != v && o.O == o.OToi && o.O == GatheringSeat(o) && CanTalk(o.O, v.O))
        .OrderBy(o => Distance(o.O, v.O)).Select(o => (Pose?)new Pose(RuleIds.TanGau, o.O, Seated: true)).FirstOrDefault();

    /// <summary>Nơi làm việc vặt; id này là loại nơi, không phải công trình cụ thể.</summary>
    private Tile? Anchor(string place, TrangThaiDanLang v) => place switch
    {
        RuleIds.GanKho => storage.FirstDoor(),
        RuleIds.GanXuong => workshops.DoorFor(v.Loai),
        RuleIds.GanChuong => animals.CoopDoors().Select(t => (Tile?)t).FirstOrDefault(),
        _ => state.OfVillage.FirstOrDefault(c => c.Loai == place && data.CongTrinh[place].IsFinished(c.DemDaQua)) is { } building ? data.CongTrinh[place].AccessAt(building.O) : null,
    };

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

    /// <summary>Một chỗ trên bờ gần nhà mình, sát nước có cá. Mỗi lượt sang một chỗ khác trong vài chỗ gần nhất.</summary>
    private (Tile Bank, Tile Water)? Shore(TrangThaiDanLang v, int turn)
    {
        if (_shoresFor != map.Version)
        {
            _shoresFor = map.Version;
            _shores = [.. from t in new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0))
                          where map.IsWalkable(t) && map.BuildingOn(t) == null
                          from water in Paths.Neighbors(t)
                          where map.Contains(water) && map.GroundAt(water).Cau
                          select (t, water)];
        }
        TrangThaiCongTrinh house = state.CongTrinhList.Find(c => c.Id == v.Nha)!;
        (Tile, Tile)[] near = [.. _shores.Where(s => IsFree(s.Bank)).OrderBy(s => Distance(s.Bank, house.O)).ThenBy(s => s.Bank.Y).ThenBy(s => s.Bank.X).Take(NearShores)];
        return near.Length == 0 ? null : near[turn % near.Length];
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

    public static IEnumerable<Tile> Around(Tile center, int range) =>
        new TileSize(2 * range + 1, 2 * range + 1).TilesFrom(new Tile(center.X - range, center.Y - range));

    /// <summary>Hai người ngồi ở hai ô này nghe được nhau.</summary>
    public static bool CanTalk(Tile a, Tile b) => Distance(a, b) <= TalkingTiles;

    public static int Distance(Tile a, Tile b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
