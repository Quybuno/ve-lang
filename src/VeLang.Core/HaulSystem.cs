using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Dân làng chở hàng trên đất về kho, theo phần Chở hàng ở mục 3 của MILESTONE_1_PLAN.md.
/// Nhận việc là giữ chỗ cả hàng trong đống lẫn chỗ trong kho, để hai người không lấy trùng.
/// </summary>
internal sealed class HaulSystem(GameData data, TrangThaiVung state, VillageMap map, StorageSystem storage)
{
    /// <summary>Nơi việc đang dở cần tới: đống hàng khi đi lấy, cửa kho khi đang gánh.</summary>
    public Tile? Goal(TrangThaiDanLang v) => v.Viec switch
    {
        null => null,
        { TrangThai: TrangThaiViec.DiLay } job => state.DongList.Find(d => d.Id == job.Dong)!.O,
        { } job => storage.DoorOf(job.Kho),
    };

    /// <summary>Tìm đống gần nhất tính theo đường đi, trong tầm một kho còn chỗ, còn hàng chưa ai giữ.</summary>
    public void Find(TrangThaiDanLang v)
    {
        (TrangThaiDong Pile, TrangThaiCongTrinh Storage, int Amount)[] choices =
        [
            .. from pile in state.DongList
               from s in storage.Accepting(pile.Mon)
               where IsInRange(s, pile.O)
               let amount = Math.Min(data.CanBang.DanLang.SucGanh, Math.Min(pile.So - Reserved(pile.Id), storage.RoomToPromise(s)))
               where amount > 0
               select (pile, s, amount),
        ];
        if (choices.Length == 0) return;

        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(v.O, map.IsWalkable);
        choices = [.. choices.Where(c => steps.ContainsKey(c.Pile.O))];
        if (choices.Length == 0) return;
        (TrangThaiDong nearest, TrangThaiCongTrinh to, int so) = choices.MinBy(c => (steps[c.Pile.O], c.Pile.Id));
        v.Viec = new ViecCho(nearest.Id, nearest.Mon, so, to.Id, TrangThaiViec.DiLay);
    }

    /// <summary>
    /// Người chơi được nhặt cả hàng đã giữ và cất vào chỗ đã giữ. Khi đó việc chưa lấy hàng giảm số lượng cho vừa, về 0 thì hủy.
    /// </summary>
    public void FitToWhatIsLeft()
    {
        foreach (TrangThaiDanLang v in state.DanLangList.AsEnumerable().Reverse())
        {
            if (v.Viec is not { TrangThai: TrangThaiViec.DiLay } job) continue;
            int left = state.DongList.Find(d => d.Id == job.Dong)?.So ?? 0;
            int over = Math.Max(Reserved(job.Dong) - left, -storage.RoomToPromise(job.Kho));
            if (over > 0) v.Viec = over < job.So ? job with { So = job.So - over } : null;
        }
    }

    private int Reserved(int pileId) =>
        state.DanLangList.Sum(v => v.Viec is { TrangThai: TrangThaiViec.DiLay } job && job.Dong == pileId ? job.So : 0);

    /// <summary>Từ tâm nền kho tới điểm gần nhất của ô hàng, tối đa <c>tam</c> ô.</summary>
    private bool IsInRange(TrangThaiCongTrinh s, Tile t)
    {
        CongTrinh def = data.CongTrinh[s.Loai];
        double x = s.O.X + def.KichThuoc.Cols / 2.0, y = s.O.Y + def.KichThuoc.Rows / 2.0;
        double dx = x - Math.Clamp(x, t.X, t.X + 1), dy = y - Math.Clamp(y, t.Y, t.Y + 1);
        return dx * dx + dy * dy <= def.Kho!.Tam * def.Kho.Tam;
    }
}
