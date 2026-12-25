using VeLang.Data;

namespace VeLang.Core;

/// <summary>Giữ cho trong một vùng luôn còn đường từ lối vào tới mọi nơi cần tới.</summary>
internal sealed class AccessSystem(GameData data, TrangThaiVung state, VillageMap map)
{
    /// <summary>Chặn thêm các ô này thì vẫn còn đủ đường hay không.</summary>
    /// <param name="alsoNeeded">Những nơi cần tới ngoài các công trình, chỗ nghỉ và lối đi của vùng.</param>
    /// <param name="moving">Công trình đang nhấc lên, coi như không còn ở chỗ cũ.</param>
    public bool StaysOpen(IEnumerable<Tile> blocked, IEnumerable<Tile> alsoNeeded, TrangThaiCongTrinh? moving = null)
    {
        TrangThaiCongTrinh[] others = [.. state.CongTrinhList.Where(c => c != moving)];
        HashSet<Tile> closed = [.. blocked, .. others.Where(c => !data.CongTrinh[c.Loai].DiQua).SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O))];
        IReadOnlyDictionary<Tile, int> reached = Paths.DistancesFrom(data.BanDo[state.BanDo].LoiVao, t => map.IsOpen(t) && !closed.Contains(t));
        return Needed(others).Concat(alsoNeeded).All(reached.ContainsKey);
    }

    /// <summary>Ô luôn phải để trống: cửa, chỗ nghỉ, lối vào, lối sang vùng khác và ô từ vùng khác sang tới.</summary>
    public bool IsNeeded(Tile t) => Needed(state.CongTrinhList).Contains(t);

    private IEnumerable<Tile> Needed(IEnumerable<TrangThaiCongTrinh> buildings)
    {
        BanDo def = data.BanDo[state.BanDo];
        return
        [
            .. buildings.Select(c => data.CongTrinh[c.Loai].AccessAt(c.O)),
            def.LoiVao, def.DiemNghi, .. def.ChoNghi.Values, .. def.LoiDi.Select(way => way.O), .. data.ArrivalTiles(def),
        ];
    }
}
