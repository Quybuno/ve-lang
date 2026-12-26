using VeLang.Data;

namespace VeLang.Core;

/// <summary>Dân làng: hộ mới dọn về, đi từng ô một theo lịch và theo việc đang chở, theo mục 3 của MILESTONE_1_PLAN.md.</summary>
internal sealed class VillagerSystem(
    GameData data, GameState game, TrangThaiVung state, VillageMap map, TimeSystem time, CalendarSystem calendar, StorageSystem storage, AnimalSystem animals, HaulSystem hauls, ChoreSystem chores, List<IGameEvent> events)
{
    public void Step()
    {
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            if (v.BuocDi == 0) Decide(v);
            if (v.OToi == v.O) continue;
            v.BuocDi++;
            if (v.BuocDi < data.CanBang.BuocMoiO) continue;
            v.O = v.OToi;
            v.BuocDi = 0;
        }
    }

    /// <summary>Đang ở trong nhà: tới giờ <c>o_nha</c> và đã về tới cửa nhà mình.</summary>
    public bool IsHome(TrangThaiDanLang v) =>
        !v.MoiVe && v.Viec == null && v.BuocDi == 0 && Doing(v) == RuleIds.ONha && v.O == HomeDoor(v);

    public Pose? PoseOf(TrangThaiDanLang v)
    {
        if (v.MoiVe || v.Viec != null || v.BuocDi != 0 || v.OToi != v.O) return null;
        string doing = Doing(v);
        if (doing is RuleIds.TuHop or RuleIds.Nghi)
            return v.O != Goal(v) ? null : (doing == RuleIds.TuHop ? chores.Chatting(v) : null) ?? new Pose(RuleIds.Ngoi, v.O with { Y = v.O.Y + 1 }, Seated: true);
        if (doing == RuleIds.DungNha) return v.O == Goal(v) ? new Pose(RuleIds.DungNha, v.O with { Y = v.O.Y - 1 }) : null;   // công trình luôn ở phía trên ô ra vào
        return FreeTimeChore(v, doing) is { } chore && chore.Place == v.O ? chore.Pose : null;
    }

    /// <summary>Hết ngày: hàng còn trên vai vào kho, việc chưa lấy hàng thì bỏ.</summary>
    public void Night()
    {
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            HaulSystem.StopPickingUp(v);
            if (v.Viec != null) storage.Unload(v);
        }
    }

    /// <summary>
    /// Sáng ra mọi người ở cửa nhà mình, rồi mỗi nhà đã xong mà chưa có chủ đón một hộ, đứng ở lối vào làng. Ai về được
    /// thì tùy làng đã có công trình người đó chờ hay chưa.
    /// </summary>
    public void Morning()
    {
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            PutAt(v, HomeDoor(v));
            v.MoiVe = false;
        }

        Tile entrance = data.BanDo[state.BanDo].LoiVao;
        foreach (TrangThaiCongTrinh house in state.CongTrinhList)
        {
            CongTrinh def = data.CongTrinh[house.Loai];
            if (def.Nguoi == null || !def.IsFinished(house.DemDaQua) || state.DanLangList.Exists(v => v.Nha == house.Id) || game.BanChoiList.Exists(b => b.Nha == house.Id)) continue;
            DanLang? newcomer = data.DanLang.Values
                .Where(d => d.VeKhi is { } when && VillageHas(when.CongTrinh) && !game.VungList.Exists(r => r.DanLangList.Exists(v => v.Loai == d.Id)))
                .MinBy(d => d.Id, StringComparer.Ordinal);
            if (newcomer == null) continue;
            state.DanLangList.Add(new TrangThaiDanLang(newcomer.Id, house.Id, entrance, entrance, buocDi: 0, moiVe: true, viec: null, ngayVe: game.Ngay));
            events.Add(new VillagerArrived(newcomer.Id, house.Id));
        }
    }

    /// <summary>Đứng ngay ở tâm một ô, không đi đâu.</summary>
    public static void PutAt(TrangThaiDanLang v, Tile t) => (v.O, v.OToi, v.BuocDi) = (t, t, 0);

    /// <summary>
    /// Đứng đúng tâm một ô: lấy hoặc cất hàng nếu tới nơi, tìm việc nếu rảnh, rồi chọn ô kế tiếp.
    /// Không lưu đường đi, nên nhà dời giữa chừng thì tự đi đường khác.
    /// </summary>
    private void Decide(TrangThaiDanLang v)
    {
        if (v.MoiVe && v.O == HomeDoor(v)) v.MoiVe = false;
        string doing = v.MoiVe ? RuleIds.ONha : Doing(v);
        bool caring = doing == RuleIds.ChamVatNuoi, working = caring || doing == RuleIds.LamViec;
        if (caring && animals.CanFeed(v.O)) animals.Feed(v.O);

        if (!working) HaulSystem.StopPickingUp(v);
        if (hauls.Goal(v) == v.O)
        {
            if (v.Viec!.TrangThai == TrangThaiViec.DiLay) storage.Load(v);
            else storage.Unload(v);
        }
        // Cho ăn xong hết các chuồng rồi mới đi nhặt trứng.
        if (working && v.Viec == null && game.BuocTrongNgay % data.CanBang.DanLang.BuocTimViec == 0 && !(caring && animals.CoopDoors().Any(animals.CanFeed)))
            hauls.Find(v, caring ? animals.Products : null);

        Tile goal = Goal(v);
        v.OToi = NextTile(v.O, goal);
        // Lối tới đống hàng vừa bị nhà chắn mất thì bỏ, để không đứng chờ mãi.
        if (v.OToi == v.O && goal != v.O && v.Viec != null) HaulSystem.StopPickingUp(v);
    }

    private Tile Goal(TrangThaiDanLang v) =>
        hauls.Goal(v) is { } job ? job
        : v.MoiVe ? HomeDoor(v)
        : Doing(v) switch
        {
            RuleIds.LamViec => FreeTimeChore(v, RuleIds.LamViec)?.Place ?? storage.FirstDoor() ?? v.O, // không có việc vặt thì đứng chờ ở cửa kho
            RuleIds.DungNha => data.CongTrinh[Site()!.Loai].AccessAt(Site()!.O),
            RuleIds.ChamVatNuoi => FreeTimeChore(v, RuleIds.ChamVatNuoi)?.Place ?? CoopToVisit(v.O) ?? v.O,
            RuleIds.TuHop => chores.GatheringSeat(v),
            RuleIds.Nghi => data.BanDo[state.BanDo].ChoNghi.TryGetValue(v.Loai, out Tile seat) ? seat : data.BanDo[state.BanDo].DiemNghi,
            _ => HomeDoor(v),
        };

    /// <summary>Đang giờ làm mà không có việc thật thì làm việc vặt. Còn con đói cho ăn được thì chưa rảnh.</summary>
    private (Tile Place, Pose Pose)? FreeTimeChore(TrangThaiDanLang v, string doing) =>
        doing == RuleIds.LamViec || doing == RuleIds.ChamVatNuoi && !animals.CoopDoors().Any(animals.CanFeed) ? chores.ChoreFor(v) : null;

    /// <summary>Việc lúc này theo lịch. Không có gì đang dựng thì buổi dựng nhà thành buổi gánh hàng.</summary>
    private string Doing(TrangThaiDanLang v) =>
        data.DanLang[v.Loai].DoingAt(time.Now, calendar.IsRaining) is var doing && doing == RuleIds.DungNha && Site() == null ? RuleIds.LamViec : doing;

    /// <summary>Công trình đang dựng, đặt trước thì làm trước.</summary>
    private TrangThaiCongTrinh? Site() => state.CongTrinhList.Find(c => !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    /// <summary>Chuồng gần nhất đang có con đói mà kho còn thức ăn. Không có chuồng nào như vậy thì chuồng gần nhất.</summary>
    private Tile? CoopToVisit(Tile from)
    {
        Tile[] doors = [.. animals.CoopDoors()], hungry = [.. doors.Where(animals.CanFeed)];
        if (hungry.Length > 0) doors = hungry;
        if (doors.Contains(from)) return from;   // đứng chờ cả buổi thì không tìm đường lại ở từng bước
        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(from, map.IsWalkable);
        doors = [.. doors.Where(steps.ContainsKey)];
        return doors.Length == 0 ? null : doors.MinBy(t => steps[t]);
    }

    /// <summary>Làng có một công trình loại này đã dựng xong, ở vùng nào cũng được.</summary>
    private bool VillageHas(string building) => game.VungList.Exists(r => r.LangId == state.LangId
        && r.CongTrinhList.Exists(c => c.Loai == building && data.CongTrinh[building].IsFinished(c.DemDaQua)));

    private Tile HomeDoor(TrangThaiDanLang v)
    {
        TrangThaiCongTrinh house = state.CongTrinhList.Find(c => c.Id == v.Nha)!;
        return data.CongTrinh[house.Loai].DoorAt(house.O);
    }

    /// <summary>Ô đầu tiên trên đường ngắn nhất tới đích; đứng yên nếu đã tới hoặc không có đường.</summary>
    private Tile NextTile(Tile from, Tile goal)
    {
        if (from == goal) return from;
        IReadOnlyDictionary<Tile, int> left = Paths.DistancesFrom(goal, map.IsWalkable);
        if (!left.TryGetValue(from, out int distance)) return from;
        return Paths.Neighbors(from).First(t => left.TryGetValue(t, out int d) && d < distance);
    }
}
