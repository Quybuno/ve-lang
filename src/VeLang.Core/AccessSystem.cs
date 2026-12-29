using VeLang.Data;

namespace VeLang.Core;

/// <summary>Giữ cho trong một vùng luôn còn đường từ lối vào tới mọi nơi cần tới.</summary>
internal sealed class AccessSystem(GameData data, TrangThaiVung state, VillageMap map)
{
    /// <summary>Chặn thêm các ô này thì vẫn còn đủ đường hay không.</summary>
    /// <param name="alsoNeeded">Những nơi cần tới ngoài các công trình, chỗ nghỉ và lối đi của vùng.</param>
    /// <param name="moving">Công trình đang nhấc lên, coi như không còn ở chỗ cũ.</param>
    /// <param name="oldSave">
    /// Đang kiểm bản lưu: lối sang vùng mở dần theo cấp thì chưa đòi, vì bản lưu cũ có thể đã dựng nhà ở đó trước khi có vùng ấy.
    /// Người chơi dời nhà đi là lại có lối.
    /// </param>
    public bool StaysOpen(IEnumerable<Tile> blocked, IEnumerable<Tile> alsoNeeded, TrangThaiCongTrinh? moving = null, bool oldSave = false)
    {
        TrangThaiCongTrinh[] others = [.. state.CongTrinhList.Where(c => c != moving)];
        HashSet<Tile> closed = [.. blocked, .. others.SelectMany(c => data.CongTrinh[c.Loai].BlockedAt(c.O))];
        bool IsOpen(Tile t) => map.IsOpen(t) && !closed.Contains(t);
        Tile entrance = data.BanDo[state.BanDo].LoiVao;
        if (!IsOpen(entrance)) return false;
        int[,] steps = Paths.StepsTo(entrance, map.Cols, map.Rows, IsOpen);
        return Needed(others, oldSave).Concat(alsoNeeded).All(t => map.Contains(t) && steps[t.X, t.Y] >= 0);
    }

    /// <summary>Ô luôn phải để trống: cửa, chỗ nghỉ, lối vào, lối sang vùng khác và ô từ vùng khác sang tới.</summary>
    public bool IsNeeded(Tile t) => Needed(state.CongTrinhList).Contains(t);

    private IEnumerable<Tile> Needed(IReadOnlyCollection<TrangThaiCongTrinh> buildings, bool oldSave = false)
    {
        BanDo def = data.BanDo[state.BanDo];
        // Lối đi chờ một cây cầu thì còn nằm trên nước, nên chưa tính cả hai chiều.
        LoiDi[] closed = [.. def.LoiDi.Where(way => way.MoKhi is { } when
            && (oldSave || when.CongTrinh is { } bridge && !buildings.Any(c => c.Loai == bridge && data.CongTrinh[bridge].IsFinished(c.DemDaQua))))];
        return
        [
            .. buildings.Where(c => !data.CongTrinh[c.Loai].Rao).Select(c => data.CongTrinh[c.Loai].AccessAt(c.O)),
            def.LoiVao, def.DiemNghi, .. def.ChoNghi.Values, .. def.LoiDi.Except(closed).Select(way => way.O),
            .. data.ArrivalTiles(def, except: [.. closed.Select(way => way.Vung)]),
        ];
    }
}
