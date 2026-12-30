using VeLang.Data;

namespace VeLang.Core;

/// <summary>Dân làng: hộ mới dọn về, đi từng ô một theo lịch và theo việc đang chở, theo mục 3 của MILESTONE_1_PLAN.md.</summary>
internal sealed class VillagerSystem(
    GameData data, GameState game, TrangThaiVung state, VillageMap map, TimeSystem time, CalendarSystem calendar, StorageSystem storage, AnimalSystem animals, WorkshopSystem workshops, HaulSystem hauls, FarmhandSystem farm, SharedHarvestSystem harvest, ChoreSystem chores, FestivalSystem festivals, FriendshipSystem friends, LivingVillageSystem living, List<IGameEvent> events)
{
    public void Step()
    {
        harvest.Step();
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            if (v.NoiChuyen is { } left)
            {
                v.NoiChuyen = left > 1 ? left - 1 : null;
                if (v.NoiChuyen == null) v.MoiVe = false;   // chào xong thì thành người trong làng
                continue;
            }
            if (v.BuocDi == 0) Decide(v);
            if (v.OToi == v.O) continue;
            v.BuocDi++;
            if (v.BuocDi < data.CanBang.StepsPerTile(map.SpeedAt(v.OToi))) continue;
            v.O = v.OToi;
            v.BuocDi = 0;
        }
    }

    /// <summary>Đang ở trong nhà: tới giờ <c>o_nha</c> và đã về tới cửa nhà mình.</summary>
    public bool IsHome(TrangThaiDanLang v) =>
        !v.MoiVe && v.Viec == null && v.BuocDi == 0 && Doing(v) == RuleIds.ONha && v.O == HomeDoor(v);

    /// <summary>Đang đi hội, không phải ở nhà, gánh dở hàng hay đón hộ mới.</summary>
    public bool IsCelebrating(TrangThaiDanLang v) => !v.MoiVe && v.Viec == null && v.NoiChuyen == null && WelcomeSpot(v) == null && Doing(v) == RuleIds.DiHoi;

    /// <summary>Chỗ người này ngồi lúc nghỉ.</summary>
    public Tile RestingSeat(TrangThaiDanLang v) => chores.RestingSeat(v);

    /// <summary>Đang ngồi ở chỗ tụ họp, ngày thường hay tối có hội, chứ không sang chơi nhà ai.</summary>
    public bool IsAtGathering(TrangThaiDanLang v) => OwnPoseOf(v) is { Seated: true } && (Doing(v) == RuleIds.DiHoi || Doing(v) == RuleIds.TuHop && CallingSeat(v) == null);

    /// <summary>Hình nhỏ trên đầu người này, theo <c>tam_trang</c>. Null khi không có gì đáng nói, hoặc đang ở nhà, đang đi hội.</summary>
    public string? MoodOf(TrangThaiDanLang v)
    {
        if (data.CanBang.TamTrang is not { } moods || v.MoiVe || festivals.Now != null || harvest.IsOn || IsHome(v)) return null;
        string doing = Doing(v);
        return moods.FirstOrDefault(m => m.Lam?.Contains(doing) != false && !(m.Nang && calendar.IsRaining) && m.Tu?.Contains(time.Now) != false
            && (!m.ViecThich || OwnPoseOf(v)?.Kind is { } kind && kind == data.DanLang[v.Loai].ThichViec))?.Id;
    }

    /// <summary>Có người đang kể chuyện thì ai ngồi quanh cũng quay về phía người ấy.</summary>
    public Pose? PoseOf(TrangThaiDanLang v) =>
        OwnPoseOf(v) is not { } pose ? null
        : pose.Seated && StorySystem.SpeakerIn(data, game) is { } speaker && speaker != v.Loai && IsAtGathering(v) && state.DanLangList.Find(o => o.Loai == speaker) is { } telling
            ? new Pose(RuleIds.TanGau, telling.O, Seated: true) : pose;

    private Pose? OwnPoseOf(TrangThaiDanLang v)
    {
        if (v.MoiVe || v.Viec != null || v.BuocDi != 0 || v.OToi != v.O || v.NoiChuyen != null || WelcomeSpot(v) != null) return null;
        string doing = Doing(v);
        if (doing == RuleIds.GatChung) return v.O == harvest.PlaceOf(v) ? harvest.PoseOf(v) : null;
        if (doing == RuleIds.DiHoi) return v.O == festivals.PlaceOf(v) ? festivals.PoseOf(v) : null;
        if (doing == RuleIds.TuHop && CallingSeat(v) is { } seat) return v.O == seat ? new Pose(RuleIds.SangChoi, v.O with { Y = v.O.Y + 1 }, Seated: true) : null;
        if (doing is RuleIds.TuHop or RuleIds.Nghi)
            return v.O != Goal(v) ? null : (doing == RuleIds.TuHop ? chores.Chatting(v) : null) ?? new Pose(RuleIds.Ngoi, v.O with { Y = v.O.Y + 1 }, Seated: true);
        if (doing == RuleIds.DungNha) return v.O == Goal(v) ? new Pose(RuleIds.DungNha, v.O with { Y = v.O.Y - 1 }) : null;   // công trình luôn ở phía trên ô ra vào
        if (doing == RuleIds.ChamVatNuoi && HerdingFrom(v) == v.O) return new Pose(RuleIds.ChoAn, v.O with { Y = v.O.Y + 1 });
        if (doing == RuleIds.LamRuong && farm.WorkAt(v.O) is { } work) return new Pose(work, v.O with { Y = v.O.Y + 1 });
        return FreeTimeChore(v, doing) is { } chore && chore.Place == v.O ? chore.Pose : null;
    }

    /// <summary>Có người mà lịch hằng ngày sẽ đưa tới gánh đống này về kho, hôm nay hoặc hôm sau.</summary>
    public bool WillCollect(TrangThaiDong pile) => state.DanLangList.Exists(v => data.DanLang[v.Loai].Lich.Any(l => l.Lam switch
    {
        RuleIds.ChamVatNuoi => animals.Products.Contains(pile.Mon),
        string shift => RuleIds.HaulingShifts.Contains(shift) && hauls.IsWithinReach(pile),
    }));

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
    /// Sáng ra mọi người ở cửa nhà mình, rồi mỗi nhà đã xong mà chưa có chủ đón một hộ, đứng ở lối vào làng. Ai cũng ở
    /// cùng vùng với công trình mình chờ, vì ngày nào cũng ra đó làm; riêng người chờ cây cầu thì ở bên nào sông cũng được.
    /// </summary>
    public void Morning()
    {
        foreach (TrangThaiDanLang v in state.DanLangList)
        {
            PutAt(v, HomeDoor(v));
            (v.MoiVe, v.NoiChuyen) = (false, null);
            if (data.DanLang[v.Loai].MoiSang?.GetValueOrDefault(calendar.Season) is { } gifts) storage.Drop(gifts, HomeDoor(v));
        }

        Tile entrance = data.BanDo[state.BanDo].LoiVao;
        foreach (TrangThaiCongTrinh house in state.OfVillage)
        {
            if (!IsEmptyHome(house)) continue;
            if (HouseholdsAway().FirstOrDefault(HasWorkplace) is not { } newcomer) continue;
            MoveIn(newcomer, house, entrance);
        }

        // Người nhà về sau, đi sau người đứng đầu hộ một bước nếu về cùng ngày.
        Tile behind = Paths.Neighbors(entrance).Where(map.IsWalkable).Append(entrance).First();
        foreach (DanLang relative in data.DanLang.Values.Where(d => d.VeKhi is { OCung: not null } when && VillageHas(when.CongTrinh) && IsAway(d)))
            if (state.DanLangList.Find(v => v.Loai == relative.VeKhi!.OCung) is { } host && state.CongTrinhList.Find(c => c.Id == host.Nha) is { } house
                && state.DanLangList.Count(v => v.Nha == house.Id) < data.CongTrinh[house.Loai].Nguoi)
                MoveIn(relative, house, behind);
    }

    /// <summary>
    /// Ai nhắn sẽ về căn nhà trống này. Mỗi nhà một người, theo đúng thứ tự sẽ dọn về: ai đủ điều kiện thì trước, còn lại thì xếp theo <c>thu_tu</c>.
    /// Null nếu nhà chưa xong, đã có chủ, hoặc không còn ai để về.
    /// </summary>
    public HouseLetter? LetterAt(int houseId)
    {
        int index = state.OfVillage.Where(IsEmptyHome).Select(c => c.Id).ToList().IndexOf(houseId);
        return index >= 0 && HouseholdsAway().OrderByDescending(HasWorkplace).ElementAtOrDefault(index) is { } person
            ? new HouseLetter(person.Id, HasWorkplace(person) ? null : person.VeKhi!.CongTrinh) : null;
    }

    private bool IsEmptyHome(TrangThaiCongTrinh c) =>
        data.CongTrinh[c.Loai] is { Nguoi: not null } def && def.IsFinished(c.DemDaQua) && !state.DanLangList.Exists(v => v.Nha == c.Id);

    /// <summary>Người đứng đầu các hộ chưa về, ai về trước thì đứng trước.</summary>
    private IEnumerable<DanLang> HouseholdsAway() =>
        data.DanLang.Values.Where(d => d.VeKhi is { OCung: null } && IsAway(d)).OrderBy(d => d.VeKhi!.ThuTu).ThenBy(d => d.Id, StringComparer.Ordinal);

    /// <summary>Đã có công trình mà người này chờ.</summary>
    private bool HasWorkplace(DanLang person) =>
        person.VeKhi!.CongTrinh is var kind && (data.CongTrinh[kind].BacCau ? VillageHas(kind) : Has(state, kind));

    /// <summary>Báo ai tối nay sang nhà người chơi. Gọi sau khi mọi người đã đứng ở chỗ buổi sáng.</summary>
    public void AnnounceCallers()
    {
        foreach (TrangThaiDanLang v in state.DanLangList.Where(v => CallingSeat(v) != null)) events.Add(new NeighborWillCall(v.Loai));
    }

    /// <summary>
    /// Chỗ người này ngồi tối nay nếu sang chơi: hai bên cửa nhà người chơi, không chắn cửa. Null nếu hôm nay không sang: chưa thân
    /// tới mức, chưa tới lượt, trời mưa, làng có hội, khác vùng, hoặc đã hết chỗ.
    /// </summary>
    private Tile? CallingSeat(TrangThaiDanLang v)
    {
        if (!Calls(v) || state.CongTrinhList.Find(c => data.CongTrinh[c.Loai] is { ChoNgu: true } def && def.IsFinished(c.DemDaQua)) is not { } home) return null;
        Tile door = data.CongTrinh[home.Loai].DoorAt(home.O);
        int before = state.DanLangList.TakeWhile(o => o != v).Count(Calls);
        return ((Tile[])[door with { X = door.X + 1 }, door with { X = door.X - 1 }]).Where(map.IsWalkable).Skip(before).Select(t => (Tile?)t).FirstOrDefault();
    }

    private bool Calls(TrangThaiDanLang v) =>
        friends.WantsToCall(v.Loai) && !v.MoiVe && festivals.Now == null && !calendar.IsRaining && data.DanLang[v.Loai].Lich.Any(l => l.Lam == RuleIds.TuHop);

    private bool IsAway(DanLang person) => !game.VungList.Exists(r => r.DanLangList.Exists(v => v.Loai == person.Id));

    private void MoveIn(DanLang person, TrangThaiCongTrinh house, Tile from)
    {
        state.DanLangList.Add(new TrangThaiDanLang(person.Id, house.Id, from, from, buocDi: 0, moiVe: true, viec: null, ngayVe: game.Ngay));
        events.Add(new VillagerArrived(person.Id, house.Id));
    }

    /// <summary>Đứng ngay ở tâm một ô, không đi đâu.</summary>
    public static void PutAt(TrangThaiDanLang v, Tile t) => (v.O, v.OToi, v.BuocDi) = (t, t, 0);

    /// <summary>
    /// Đứng đúng tâm một ô: lấy hoặc cất hàng nếu tới nơi, tìm việc nếu rảnh, rồi chọn ô kế tiếp.
    /// Không lưu đường đi, nên nhà dời giữa chừng thì tự đi đường khác.
    /// </summary>
    private void Decide(TrangThaiDanLang v)
    {
        if (v.MoiVe && v.O == HomeDoor(v) && !WaitsForWelcome(v)) v.MoiVe = false;
        string doing = v.MoiVe || WelcomeSpot(v) != null ? RuleIds.ONha : Doing(v);
        bool caring = doing == RuleIds.ChamVatNuoi, farming = doing == RuleIds.LamRuong, working = caring || farming || doing == RuleIds.LamViec;
        if (caring && animals.CanFeed(v.O)) animals.Feed(v.O);
        if (doing == RuleIds.GatChung) harvest.Work(v);
        if (caring && v.Viec == null && HerdingFrom(v) == v.O && game.BuocTrongNgay % data.CanBang.FieldWorkSteps == 0) Tend(v, farm.Herd);
        if (farming && v.Viec == null && game.BuocTrongNgay % data.CanBang.FieldWorkSteps == 0 && farm.WorkAt(v.O) != null) Tend(v, farm.Work);

        if (WaitingShop(v) == v.O) workshops.StartFor(v.Loai);
        if (v.Viec == null) living.Arrive(v.Loai, state, v.O);

        if (!working) HaulSystem.StopPickingUp(v);
        if (hauls.Goal(v) == v.O)
        {
            if (v.Viec!.TrangThai == TrangThaiViec.DiLay) storage.Load(v);
            else storage.Unload(v);
        }
        // Cho ăn xong hết các chuồng rồi mới đi nhặt trứng, xong ruộng rồi mới đi gánh hàng.
        if (working && v.Viec == null && game.BuocTrongNgay % data.CanBang.DanLang.BuocTimViec == 0 && !(caring && (animals.CoopDoors().Any(animals.CanFeed) || HerdingFrom(v) != null))
            && !(farming && farm.NextTile(v.O) != null) && WaitingShop(v) == null)
            hauls.Find(v, caring ? animals.Products : null);

        Tile goal = Goal(v);
        v.OToi = NextTile(v.O, goal);
        // Lối tới đống hàng vừa bị nhà chắn mất thì bỏ, để không đứng chờ mãi.
        if (v.OToi == v.O && goal != v.O && v.Viec != null) HaulSystem.StopPickingUp(v);
    }

    private Tile Goal(TrangThaiDanLang v) =>
        hauls.Goal(v) is { } job ? job
        : v.MoiVe ? HomeDoor(v)
        : WelcomeSpot(v) is { } spot ? spot
        : WaitingShop(v) is { } shop ? shop
        : Doing(v) is RuleIds.LamViec or RuleIds.ViecRieng or RuleIds.Nghi && living.HappeningSpot(v.Loai, state) is { } happening ? happening
        : Doing(v) is not (RuleIds.DiHoi or RuleIds.GatChung) && living.ErrandGoal(v.Loai, state) is { } errand ? errand
        : Doing(v) switch
        {
            RuleIds.LamViec => FreeTimeChore(v, RuleIds.LamViec)?.Place ?? storage.FirstDoor() ?? v.O, // không có việc vặt thì đứng chờ ở cửa kho
            RuleIds.DungNha => data.CongTrinh[Site()!.Loai].AccessAt(Site()!.O),
            RuleIds.GatChung => harvest.PlaceOf(v),
            RuleIds.ChamVatNuoi => HerdingFrom(v) ?? FreeTimeChore(v, RuleIds.ChamVatNuoi)?.Place ?? CoopToVisit(v.O) ?? v.O,
            RuleIds.LamRuong => farm.NextTile(v.O) ?? FreeTimeChore(v, RuleIds.LamRuong)?.Place ?? storage.FirstDoor() ?? v.O,
            RuleIds.ViecRieng => FreeTimeChore(v, RuleIds.ViecRieng)?.Place ?? chores.RestingSeat(v),
            RuleIds.TuHop => CallingSeat(v) ?? chores.GatheringSeat(v),
            RuleIds.DiHoi => festivals.PlaceOf(v),
            RuleIds.Nghi => chores.RestingSeat(v),
            _ => HomeDoor(v),
        };

    /// <summary>
    /// Cửa xưởng mình trông, khi tới giờ làm và xưởng đang chờ người. Con đói và ruộng khô thì lo trước, gánh hàng thì để sau.
    /// Null nếu không phải ra xưởng.
    /// </summary>
    private Tile? WaitingShop(TrangThaiDanLang v) =>
        v.Viec != null || v.MoiVe || WelcomeSpot(v) != null ? null
        : Doing(v) switch
        {
            RuleIds.LamViec or RuleIds.ViecRieng => workshops.WaitingFor(v.Loai),
            RuleIds.LamRuong when farm.NextTile(v.O) == null => workshops.WaitingFor(v.Loai),
            RuleIds.ChamVatNuoi when !animals.CoopDoors().Any(animals.CanFeed) && HerdingFrom(v) == null => workshops.WaitingFor(v.Loai),
            _ => null,
        };

    private void Tend(TrangThaiDanLang v, Action<Tile> work)
    {
        work(v.O);
        events.Add(new FieldTended(v.Loai, v.O));
    }

    /// <summary>Ô ruộng mà người trông vật nuôi phải lùa đàn vật ra, sau khi đã cho ăn hết lượt. Null nếu không có.</summary>
    private Tile? HerdingFrom(TrangThaiDanLang v) => animals.CoopDoors().Any(animals.CanFeed) ? null : farm.HerdingTile(v.O);

    /// <summary>Đang giờ làm mà không có việc thật thì làm việc vặt. Còn con đói cho ăn được, còn ruộng phải làm thì chưa rảnh.</summary>
    private (Tile Place, Pose Pose)? FreeTimeChore(TrangThaiDanLang v, string doing) => doing switch
    {
        RuleIds.LamViec or RuleIds.ViecRieng => chores.ChoreFor(v),
        RuleIds.ChamVatNuoi => animals.CoopDoors().Any(animals.CanFeed) ? null : chores.ChoreFor(v),
        RuleIds.LamRuong => farm.NextTile(v.O) != null ? null : chores.ChoreFor(v),
        _ => null,
    };

    /// <summary>
    /// Hộ mới về tới cửa thì đứng chờ người ra đón, gặp nhau rồi thì cả hai bắt đầu nói chuyện. Không ai ra đón được thì thôi,
    /// không bắt người mới đứng mãi.
    /// </summary>
    /// <returns>False thì vào nhà luôn.</returns>
    private bool WaitsForWelcome(TrangThaiDanLang guest)
    {
        if (state.DanLangList.Find(v => WelcomeSpot(v) != null) is not { } host) return false;
        if (Newcomer() != guest) return true;   // đang đón nhà khác, lát nữa sang đây
        Tile spot = WelcomeSpot(host)!.Value;
        if (host.O == spot && host.BuocDi == 0) return (host.NoiChuyen = guest.NoiChuyen = data.CanBang.GreetingSteps) != null;
        return game.BuocTrongNgay % data.CanBang.DanLang.BuocTimViec != 0 || Paths.DistancesFrom(host.O, map.IsWalkable).ContainsKey(spot);
    }

    /// <summary>Hộ mới đang cần người đón: ai đã đứng ở cửa thì trước.</summary>
    private TrangThaiDanLang? Newcomer() => state.DanLangList.Where(v => v.MoiVe).MinBy(v => v.O != HomeDoor(v));

    /// <summary>Chỗ người này đứng để đón hộ mới: cạnh ô cửa, không chắn cửa. Null nếu không phải người ra đón, không có ai để đón, hoặc hết chỗ.</summary>
    private Tile? WelcomeSpot(TrangThaiDanLang host)
    {
        if (!data.DanLang[host.Loai].DonNguoiMoi || host.MoiVe || Newcomer() is not { } guest) return null;
        Tile door = HomeDoor(guest);
        foreach (Tile t in (Tile[])[door with { X = door.X + 1 }, door with { X = door.X - 1 }, door with { Y = door.Y + 1 }])
            if (map.IsWalkable(t)) return t;
        return null;
    }

    /// <summary>
    /// Việc lúc này theo lịch. Không có gì đang dựng thì buổi dựng nhà thành buổi gánh hàng. Ngày hội thì cả làng theo lịch hội,
    /// chỉ người trông vật nuôi cho ăn xong mới ra sau.
    /// </summary>
    private string Doing(TrangThaiDanLang v) =>
        festivals.Now is { } part
            ? part.Kieu == RuleIds.ONha ? RuleIds.ONha
            : data.DanLang[v.Loai].Lich.Any(l => l.Lam == RuleIds.ChamVatNuoi) && animals.CoopDoors().Any(animals.CanFeed) ? RuleIds.ChamVatNuoi
            : RuleIds.DiHoi
        : harvest.IsOn ? (data.DanLang[v.Loai].Lich.Any(l => l.Lam == RuleIds.ChamVatNuoi) && animals.CoopDoors().Any(animals.CanFeed) ? RuleIds.ChamVatNuoi : RuleIds.GatChung)
        : data.DanLang[v.Loai].DoingAt(time.Now, calendar.IsRaining) is var doing && doing == RuleIds.DungNha && Site() == null ? RuleIds.LamViec : doing;

    /// <summary>Công trình đang dựng, đặt trước thì làm trước.</summary>
    private TrangThaiCongTrinh? Site() => state.OfVillage.FirstOrDefault(c => !data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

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
    private bool VillageHas(string building) => game.VungList.Exists(r => r.LangId == state.LangId && Has(r, building));

    private bool Has(TrangThaiVung region, string building) => region.OfVillage.Any(c => c.Loai == building && data.CongTrinh[building].IsFinished(c.DemDaQua));

    private Tile HomeDoor(TrangThaiDanLang v)
    {
        TrangThaiCongTrinh house = state.CongTrinhList.Find(c => c.Id == v.Nha)!;
        return data.CongTrinh[house.Loai].DoorAt(house.O);
    }

    /// <summary>Ô đầu tiên trên đường ngắn nhất tới đích; đứng yên nếu đã tới hoặc không có đường.</summary>
    private Tile NextTile(Tile from, Tile goal)
    {
        if (from == goal) return from;
        if (!map.IsWalkable(goal)) return from;
        int[,] left = Paths.StepsTo(goal, map.Cols, map.Rows, map.IsWalkable);
        int distance = left[from.X, from.Y];
        return distance < 0 ? from : Paths.Neighbors(from).First(t => map.Contains(t) && left[t.X, t.Y] >= 0 && left[t.X, t.Y] < distance);
    }
}
