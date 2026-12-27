using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Dân làng chở hàng trên đất về kho, lúa còn ướt thì ra sân phơi, theo phần Chở hàng ở mục 3 của MILESTONE_1_PLAN.md và phần
/// Gánh hàng ở mục 3 của MILESTONE_3_PLAN.md.
/// Nhận việc là giữ chỗ cả hàng trong đống lẫn chỗ trong kho, để hai người không lấy trùng.
/// </summary>
internal sealed class HaulSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, StorageSystem storage, HelpSystem help)
{
    /// <summary>Một chuyến ghé nhiều nhất chừng này đống.</summary>
    private const int MaxStops = 3;

    /// <summary>Nơi việc đang dở cần tới: đống hàng khi đi lấy, cửa kho hoặc một ô trên sân phơi khi đang gánh.</summary>
    public Tile? Goal(TrangThaiDanLang v) => v.Viec switch
    {
        null => null,
        { TrangThai: TrangThaiViec.DiLay } job => state.DongList.Find(d => d.Id == job.Dong)!.O,
        { } job => storage.UnloadingSpot(job.Kho),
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
               where map.DriesInto(pile.O, pile.Mon) == null   // đang phơi thì để yên
               from s in storage.Destinations(pile.Mon)
               where MayBring(pile, s, only)
               let amount = Math.Min(help.HaulLimit(state.LangId), Math.Min(pile.So - Reserved(pile.Id), storage.RoomToPromise(s)))
               where amount > 0
               select (pile, s, amount),
        ];
        if (choices.Length == 0) return;

        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(v.O, map.IsWalkable);
        choices = [.. choices.Where(c => steps.ContainsKey(c.Pile.O))];
        if (choices.Length == 0) return;
        (TrangThaiDong nearest, TrangThaiCongTrinh to, int so) = choices.MinBy(c => (steps[c.Pile.O], c.Pile.Id, data.CongTrinh[c.Storage.Loai].Kho?.Loai.Count, c.Storage.Id));
        v.Viec = new ViecCho(nearest.Id, nearest.Mon, so, to.Id, TrangThaiViec.DiLay);
        FillTheLoad(v, nearest, to, only);
    }

    /// <summary>Gánh chưa đầy thì ghé thêm đống cùng món gần đống vừa rồi. Giữ chỗ mọi đống ngay từ lúc nhận việc.</summary>
    private void FillTheLoad(TrangThaiDanLang v, TrangThaiDong last, TrangThaiCongTrinh to, IReadOnlySet<string>? only)
    {
        ViecCho job = v.Viec!;
        List<ChangGhe> stops = [.. job.Stops()];
        while (stops.Count < MaxStops)
        {
            int room = Math.Min(help.HaulLimit(state.LangId) - stops.Sum(s => s.So), storage.RoomToPromise(to));
            TrangThaiDong[] more = [.. state.DongList.Where(d => d.Mon == job.Mon && !stops.Exists(s => s.Dong == d.Id) && d.So > Reserved(d.Id)
                && map.DriesInto(d.O, d.Mon) == null && MayBring(d, to, only))];
            if (room <= 0 || more.Length == 0) return;
            IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(last.O, map.IsWalkable);
            if (more.Where(d => steps.TryGetValue(d.O, out int far) && far <= data.CanBang.DanLang.TamGheThem).MinBy(d => (steps[d.O], d.Id)) is not { } next) return;
            stops.Add(new ChangGhe(next.Id, Math.Min(room, next.So - Reserved(next.Id))));
            v.Viec = job.With(onShoulder: 0, stops);
            last = next;
        }
    }

    /// <summary>Sân phơi nhận hàng ở khắp vùng, kho thì chỉ trong tầm. Hàng trên đất riêng của người chơi máy thì để họ.</summary>
    private bool MayBring(TrangThaiDong pile, TrangThaiCongTrinh to, IReadOnlySet<string>? only) =>
        !game.IsOnPlot(data, state, pile.O) && (only?.Contains(pile.Mon) ?? (data.CongTrinh[to.Loai] is var def && (def.Kho == null || def.Reaches(to.O, pile.O, help.Upgraded(def.Kho, state.LangId).Tam))));

    /// <summary>Thôi không ghé đống nào nữa: vai đang có hàng thì gánh về, chưa có gì thì bỏ việc.</summary>
    public static void StopPickingUp(TrangThaiDanLang v)
    {
        if (v.Viec is { TrangThai: TrangThaiViec.DiLay } job) v.Viec = job.With(job.DaGom, []);
    }

    /// <summary>
    /// Người chơi được nhặt cả hàng đã giữ và cất vào chỗ đã giữ. Khi đó chuyến đang đi lấy giảm số lượng cho vừa, giảm từ đống
    /// ghé sau cùng; đống nào về 0 thì khỏi ghé.
    /// </summary>
    public void FitToWhatIsLeft()
    {
        foreach (TrangThaiDanLang v in state.DanLangList.AsEnumerable().Reverse())
        {
            if (v.Viec is not { TrangThai: TrangThaiViec.DiLay } job) continue;
            int noRoom = Math.Max(0, -storage.RoomToPromise(job.Kho));
            List<ChangGhe> stops = [.. job.Stops()];
            for (int i = stops.Count - 1; i >= 0; i--)
            {
                int left = state.DongList.Find(d => d.Id == stops[i].Dong)?.So ?? 0;
                int cut = Math.Min(stops[i].So, Math.Max(Reserved(stops[i].Dong) - left, noRoom));
                noRoom = Math.Max(0, noRoom - cut);
                stops[i] = stops[i] with { So = stops[i].So - cut };
            }
            if (stops.Sum(s => s.So) < job.ToPickUp()) v.Viec = job.With(job.DaGom, [.. stops.Where(s => s.So > 0)]);
        }
    }

    /// <summary>Đống này nằm trong tầm một kho nhận món đó, dù lúc này kho có còn chỗ hay không.</summary>
    public bool IsWithinReach(TrangThaiDong pile) => storage.Destinations(pile.Mon).Any(s => MayBring(pile, s, only: null));

    private int Reserved(int pileId) =>
        state.DanLangList.Sum(v => v.Viec?.Stops().Where(s => s.Dong == pileId).Sum(s => s.So) ?? 0);
}
