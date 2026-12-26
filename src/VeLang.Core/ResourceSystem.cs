using VeLang.Data;

namespace VeLang.Core;

/// <summary>Cây gỗ, cỏ, đất sét, cua ốc: lấy đi và có lại.</summary>
internal sealed class ResourceSystem(
    GameData data, GameState game, TrangThaiVung state, VillageMap map, AccessSystem access, StorageSystem storage, CalendarSystem calendar)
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
            if (def.MocLai?.Phan != null) continue;
            if (!IsDue(def.MocLai, taken) || IsOccupied(taken.O) || (!def.Di && !access.StaysOpen([taken.O], []))) continue;
            state.DaLayList.Remove(taken);
            map.Refresh();
        }
        Scatter();
    }

    /// <summary>
    /// Những chỗ có thể có cua ốc mà ngày này không có con nào. Xếp mọi chỗ theo một con số tính từ ngày và ô rồi chỉ lấy phần đầu,
    /// nên hôm nào cũng có, mà mỗi hôm một nơi.
    /// </summary>
    public static IEnumerable<Tile> EmptySpots(GameData data, BanDo map, int day) =>
        data.TaiNguyen.Values.Where(r => r.MocLai?.Phan != null).SelectMany(r =>
        {
            Tile[] spots = [.. map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => map.Nen[t.Y][t.X] == r.KyHieu)];
            return spots.OrderBy(t => Dice.Roll(day, t.X, t.Y)).Skip((int)Math.Ceiling(spots.Length * r.MocLai!.Phan!.Value));
        });

    /// <summary>Cua ốc của ngày mai. Chỗ nào không có, hoặc đang vướng, thì coi như đã lấy.</summary>
    private void Scatter()
    {
        BanDo def = data.BanDo[state.BanDo];
        HashSet<Tile> empty = [.. EmptySpots(data, def, game.Ngay + 1)];
        state.DaLayList.RemoveAll(taken => map.OriginalResourceAt(taken.O)!.MocLai?.Phan != null);
        foreach (Tile t in def.KichThuoc.TilesFrom(new Tile(0, 0)))
            if (map.OriginalResourceAt(t)?.MocLai?.Phan != null && (empty.Contains(t) || IsOccupied(t))) state.DaLayList.Add(new TaiNguyenDaLay(t, game.Ngay));
        map.Refresh();
    }

    /// <summary>Có đông người chơi máy: thứ bị lấy lâu nhất mà chỗ đó đang trống thì mọc lại ngay giữa ngày.</summary>
    /// <param name="isBusy">Có người đứng ở đó hoặc ngay cạnh.</param>
    /// <returns>Ô vừa mọc, null nếu chưa chỗ nào mọc được.</returns>
    public Tile? GrowOldest(Func<Tile, bool> isBusy)
    {
        TaiNguyenDaLay? oldest = state.DaLayList.Find(taken => map.OriginalResourceAt(taken.O)!.MocLai?.Phan == null && !IsOccupied(taken.O) && !isBusy(taken.O)
            && (map.OriginalResourceAt(taken.O)!.Di || access.StaysOpen([taken.O], [])));
        if (oldest == null) return null;
        state.DaLayList.Remove(oldest);
        map.Refresh();
        return oldest.O;
    }

    private bool IsDue(MocLai? again, TaiNguyenDaLay taken) =>
        again != null && (again.SauMua && calendar.IsRaining || again.SoDem is { } nights && game.Ngay + 1 - taken.Ngay >= nights);

    private bool IsOccupied(Tile t) =>
        map.BuildingOn(t) != null || access.IsNeeded(t) || state.DongList.Exists(d => d.O == t);
}
