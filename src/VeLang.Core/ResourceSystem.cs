using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cây gỗ, cỏ, đất sét: lấy đi và mọc lại.</summary>
internal sealed class ResourceSystem(
    GameState game, TrangThaiVung state, VillageMap map, AccessSystem access, StorageSystem storage, CalendarSystem calendar)
{
    /// <summary>Ô chỉ còn nền, hàng rơi tại chỗ.</summary>
    public void Gather(Tile t)
    {
        IReadOnlyDictionary<string, int> goods = map.ResourceAt(t)!.Ra;
        state.DaLayList.Add(new TaiNguyenDaLay(t, game.Ngay));
        map.Refresh();
        storage.Drop(goods, t);
    }

    /// <summary>Gọi trước khi sang ngày. Chỗ đang vướng thì chưa mọc, đêm sau xét lại.</summary>
    public void Night()
    {
        foreach (TaiNguyenDaLay taken in state.DaLayList.ToArray())
        {
            TaiNguyen def = map.OriginalResourceAt(taken.O)!;
            if (!IsDue(def.MocLai, taken) || IsOccupied(taken.O) || (!def.Di && !access.StaysOpen([taken.O], []))) continue;
            state.DaLayList.Remove(taken);
            map.Refresh();
        }
    }

    private bool IsDue(MocLai? again, TaiNguyenDaLay taken) =>
        again != null && (again.SauMua && calendar.IsRaining || again.SoDem is { } nights && game.Ngay + 1 - taken.Ngay >= nights);

    private bool IsOccupied(Tile t) =>
        map.BuildingOn(t) != null || access.IsNeeded(t) || state.DongList.Exists(d => d.O == t);
}
