using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Đổi công: sáng nào lúa chín rộ thì cả làng ra ruộng gặt chung với người chơi, xong thì người chơi mời một bữa cơm mới. Chỉ phải nhớ
/// ngày gặt và ngày ăn, còn ai gặt ô nào thì suy từ chỗ đứng, nên lưu rồi nạp vẫn như cũ.
/// </summary>
internal sealed class SharedHarvestSystem(
    GameData data, GameState game, TrangThaiVung state, TimeSystem time, CalendarSystem calendar, FieldSystem fields, FarmhandSystem farm, ChoreSystem chores, VillageStock stock, FestivalSystem festivals, FriendshipSystem friends, List<IGameEvent> events)
{
    /// <summary>Đang gặt dở, để biết lúc nào thì ô cuối vừa xong.</summary>
    private bool _wasOn;

    private ChiSoDoiCong? Rules => data.CanBang.DoiCong;

    /// <summary>Sáng nay cả làng gặt chung, và vẫn còn lúa chưa gặt.</summary>
    public bool IsOn => Rules is { } rules && state.VuGat?.NgayGat == game.Ngay && time.Now < rules.Den && RipeTiles().Any();

    /// <summary>Mọi người đã xuống liềm, không còn đứng chờ nhau.</summary>
    private bool HasStarted => time.Now >= Rules!.Tu;

    /// <summary>Sáng ra lúa chín đủ nhiều, trời tạnh, làng không có hội thì gọi nhau ra gặt.</summary>
    public void Morning()
    {
        _wasOn = false;
        if (Rules is not { } rules || calendar.IsRaining || festivals.IsHeldOn(game.Ngay) || Crew().Count < rules.ItNguoi || RipeTiles().Count() < rules.ItNhat) return;
        state.VuGat = new VuGat(game.Ngay, NgayCom: null);
        events.Add(new SharedHarvestCalled(Crew().Count));
    }

    public void Step()
    {
        bool on = IsOn;
        if (_wasOn && !on && !RipeTiles().Any()) events.Add(new SharedHarvestDone());
        _wasOn = on;
    }

    /// <summary>
    /// Ô người này gặt. Ruộng chia sẵn theo người nên không ai giành của ai; hết phần mình thì sang đỡ người khác. Người đã đứng vào ô
    /// còn lúa thì gặt cho xong ô ấy.
    /// </summary>
    public Tile PlaceOf(TrangThaiDanLang v)
    {
        List<TrangThaiDanLang> crew = Crew();
        int turn = crew.IndexOf(v);
        Tile[] ripe = [.. RipeTiles()];
        Tile[] own = [.. ripe.Where(t => (t.X + 3 * t.Y) % crew.Count == turn)];
        if (own.Length == 0) own = [.. ripe.Where(t => !state.DanLangList.Exists(o => o != v && (o.O == t || o.OToi == t)))];
        return own.Length == 0 ? v.O : own.OrderBy(t => ChoreSystem.Distance(t, v.O)).ThenBy(t => t.Y).ThenBy(t => t.X).First();
    }

    /// <summary>Mỗi người xuống liềm lệch nhau một nhịp, để hàng rơi đều chứ không cùng lúc.</summary>
    public void Work(TrangThaiDanLang v)
    {
        List<TrangThaiDanLang> crew = Crew();
        int period = Math.Max(1, (int)Math.Round(Rules!.GiayGat * data.CanBang.BuocMoiGiay));
        if (HasStarted && (game.BuocTrongNgay + crew.IndexOf(v) * period / crew.Count) % period == 0 && farm.WorkAt(v.O) == RuleIds.Gat) fields.Harvest(v.O);
    }

    public Pose PoseOf(TrangThaiDanLang v) =>
        new(HasStarted && farm.WorkAt(v.O) == RuleIds.Gat ? RuleIds.Gat : RuleIds.TanGau, v.O with { Y = v.O.Y + 1 });

    /// <summary>Đứng ở chỗ làng hay tụ thì mời được cả làng ăn cơm mới, khi đã gặt chung xong mà chưa mời. Hôm nào mời cũng được.</summary>
    public bool CanInvite(Tile t) => IsInvitingAt(t) && Meal() != null;

    /// <summary>Tới lúc mời được rồi, chỉ là kho chưa đủ để nấu.</summary>
    public bool LacksFood(Tile t) => IsInvitingAt(t) && Meal() == null;

    /// <summary>Chỉ gọi khi <see cref="CanInvite"/>.</summary>
    public void Invite()
    {
        stock.Take(Meal()!);
        int day = time.Now < Rules!.MoiTruoc ? game.Ngay : game.Ngay + 1;
        while (calendar.RainsOn(day) || festivals.IsHeldOn(day)) day++;
        state.VuGat = state.VuGat! with { NgayCom = day };
        foreach (TrangThaiDanLang v in Crew()) friends.AddPoints(v.Loai, Rules.Diem);
        events.Add(new MealPlanned(Tonight: day == game.Ngay));
    }

    /// <summary>Nấu bằng gì: cách đầu tiên mà kho đủ.</summary>
    public IReadOnlyDictionary<string, int>? Meal() => Rules?.Com.FirstOrDefault(stock.Has);

    private bool IsInvitingAt(Tile t) => Rules != null && state.VuGat is { NgayCom: null } && t == chores.GatheringPlace && !IsOn;

    private List<TrangThaiDanLang> Crew() => [.. state.DanLangList.Where(v => !v.MoiVe)];

    /// <summary>Ruộng chung đã chín. Ruộng riêng của người chơi máy thì chủ tự gặt, ô người chơi đang gặt dở thì để cho người chơi.</summary>
    private IEnumerable<Tile> RipeTiles() => state.RuongList.Where(c => data.Cay[c.Cay].DoiCong).Select(c => c.O).Where(t => farm.WorkAt(t) == RuleIds.Gat);
}
