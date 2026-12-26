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

    /// <summary>
    /// Tìm đống gần nhất tính theo đường đi, trong tầm một kho còn chỗ, còn hàng chưa ai giữ. Nhiều kho cùng nhận thì chọn
    /// kho nhận ít loại hơn, để thóc vào kho thóc và chừa chỗ trong kho nhỏ.
    /// </summary>
    /// <param name="only">Chỉ mang những món này, và ngoài tầm kho cũng mang. Null là mọi món trong tầm.</param>
    public void Find(TrangThaiDanLang v, IReadOnlySet<string>? only = null)
    {
        (TrangThaiDong Pile, TrangThaiCongTrinh Storage, int Amount)[] choices =
        [
            .. from pile in state.DongList
               from s in storage.Accepting(pile.Mon)
               where only?.Contains(pile.Mon) ?? Reaches(s, pile)
               let amount = Math.Min(data.CanBang.DanLang.SucGanh, Math.Min(pile.So - Reserved(pile.Id), storage.RoomToPromise(s)))
               where amount > 0
               select (pile, s, amount),
        ];
        if (choices.Length == 0) return;

        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(v.O, map.IsWalkable);
        choices = [.. choices.Where(c => steps.ContainsKey(c.Pile.O))];
        if (choices.Length == 0) return;
        (TrangThaiDong nearest, TrangThaiCongTrinh to, int so) = choices.MinBy(c => (steps[c.Pile.O], c.Pile.Id, data.CongTrinh[c.Storage.Loai].Kho!.Loai.Count, c.Storage.Id));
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

    /// <summary>Đống này nằm trong tầm một kho nhận món đó, dù lúc này kho có còn chỗ hay không.</summary>
    public bool IsWithinReach(TrangThaiDong pile) => storage.Accepting(pile.Mon).Any(s => Reaches(s, pile));

    private bool Reaches(TrangThaiCongTrinh s, TrangThaiDong pile) => data.CongTrinh[s.Loai] is var def && def.Reaches(s.O, pile.O, def.Kho!.Tam);

    private int Reserved(int pileId) =>
        state.DanLangList.Sum(v => v.Viec is { TrangThai: TrangThaiViec.DiLay } job && job.Dong == pileId ? job.So : 0);
}
