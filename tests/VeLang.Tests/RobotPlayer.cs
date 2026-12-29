using VeLang.Core;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Tay chân và mắt chung của mọi máy chơi thử. Chỉ dùng những gì phần hình cũng dùng: đi từng bước, bấm E từng việc, xem
/// trạng thái. Làm việc gì thì từng loại máy tự quyết.
/// </summary>
/// <param name="detour">Đi vòng: quãng đường thật dài gấp mấy lần đường ngắn nhất.</param>
internal abstract class RobotPlayer(GameData data, double detour, bool withCompanions)
{
    protected readonly Simulation _sim = Simulation.NewGame(data, withCompanions);
    protected readonly GameData _data = data;
    protected readonly bool _withCompanions = withCompanions;

    /// <summary>Số giây thật đã chơi trong ngày.</summary>
    protected double _seconds;

    public ISimulation Sim => _sim;

    // ---- Nhìn quanh ----

    protected string Main => _data.BanDo.Values.First(_data.HasBed).VungId;
    protected TrangThaiVung Village => _sim.State.Vung.First(v => v.VungId == Main);
    protected TrangThaiVung Here => _sim.Region;
    protected SoHang? Hand => _sim.State.NguoiChoi.Tay;
    protected ClockTime Now => _data.CanBang.TimeAt(_sim.State.BuocTrongNgay);
    protected Tile Standing => new((int)Math.Floor(_sim.State.NguoiChoi.X), (int)Math.Floor(_sim.State.NguoiChoi.Y));

    protected int Distance(Tile t) => Math.Abs(t.X - Standing.X) + Math.Abs(t.Y - Standing.Y);
    protected IEnumerable<TrangThaiCongTrinh> Finished(TrangThaiVung region) => region.CongTrinh.Where(c => c.Chu == null && _data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));

    /// <summary>Đất của người chơi máy tự lập, không phải việc của người chơi.</summary>
    protected bool IsNeighbours(TrangThaiVung region, Tile t) => region == Village && _sim.State.BanChoi != null && _data.BanChoi.Dat.Any(d => d.Khu.Contains(t));

    protected IEnumerable<TrangThaiCongTrinh> Yards() => Finished(Village).Where(c => _data.CongTrinh[c.Loai].Phoi != null);
    protected IEnumerable<TrangThaiCongTrinh> Storages(string item) => Finished(Village).Where(c => c.Ton is { } stock
        && _data.CongTrinh[c.Loai].Kho!.Loai.Contains(_data.Mon[item].Loai) && stock.Values.Sum() < _data.CongTrinh[c.Loai].Kho!.SucChua);

    protected bool CanPutAway(string item) => _data.Mon[item].Loai switch
    {
        RuleIds.DoNhe => true,
        RuleIds.DoUot => Yards().Any(),
        _ => Storages(item).Any(),
    };

    /// <summary>Có hàng xóm thì đống ngoài đất làng thường là của họ: chỉ nhặt đống ngay cạnh, là gỗ mình vừa đốn.</summary>
    private bool IsWithinReach(TrangThaiVung region, Tile t) => _sim.State.BanChoi == null
        || region == Village && _data.BanChoi.DatLang.Contains(t) || region.VungId == Here.VungId && Distance(t) <= 8;

    /// <summary>Các đống nhặt được: hàng đang phơi thì để yên.</summary>
    protected IEnumerable<TrangThaiDong> Piles(TrangThaiVung region) => region.Dong.Where(d => !IsNeighbours(region, d.O) && IsWithinReach(region, d.O)).Where(d =>
        _data.Mon[d.Mon].Loai != RuleIds.DoUot || !Yards().Any(c => region == Village && _data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(d.O)));

    protected TrangThaiRuong[] Crops() => [.. Village.Ruong.Where(c => !IsNeighbours(Village, c.O)).OrderBy(c => c.O.Y).ThenBy(c => c.O.Y % 2 == 0 ? c.O.X : -c.O.X)];
    protected bool IsRipe(TrangThaiRuong crop) => crop.Lon >= _data.Cay[crop.Cay].SoDemChin;
    protected int InBag(string item) => _sim.State.NguoiChoi.Tui.Where(s => s.Mon == item).Sum(s => s.So);
    protected string? Collector(string item) => _data.DanLang.Values.FirstOrDefault(d => d.NhanDoCu?.Contains(item) == true)?.Id;

    protected IEnumerable<Tile> FreeFields(bool flooded)
    {
        BanDo map = _data.BanDo[Village.BanDo];
        return map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => _data.GroundOf(map.Nen[t.Y][t.X], _sim.Season) is { Gieo: true } ground && ground.Ngap == flooded && !IsNeighbours(Village, t)
            && (_sim.State.BanChoi == null || _data.BanChoi.DatLang.Contains(t))   // bản đồ rộng còn ruộng hoang ở xa, đi gieo thì hết ngày
            && !Village.Ruong.Any(c => c.O == t) && !Village.Dong.Any(d => d.O == t));
    }

    /// <summary>Tài nguyên còn trên mặt đất ở vùng này, gần nhất trước.</summary>
    protected IEnumerable<Tile> Nearest(TrangThaiVung region, TaiNguyen resource)
    {
        BanDo map = _data.BanDo[region.BanDo];
        return map.KichThuoc.TilesFrom(new Tile(0, 0)).Where(t => map.Nen[t.Y][t.X] == resource.KyHieu && !region.DaLay.Any(d => d.O == t)
            && !region.CongTrinh.Any(c => _data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(t))).OrderBy(Distance);
    }

    /// <summary>Cửa nhà mình, chưa dựng xong nhà thì cửa nhà đang cho ngủ nhờ.</summary>
    protected Tile HomeDoor() => (Finished(Village).FirstOrDefault(c => _data.CongTrinh[c.Loai].ChoNgu) ?? Finished(Village).First(c => _data.CongTrinh[c.Loai].NguNho)) is var home
        ? _data.CongTrinh[home.Loai].DoorAt(home.O) : default;

    // ---- Tay chân ----

    /// <summary>Đi tới đứng cạnh một ô, quay mặt vào và bấm E, nếu phím E đúng là làm việc này ở ô này.</summary>
    protected bool Do(string action, string region, Tile t)
    {
        if (!FaceTile(region, t)) return false;
        while (_sim.Check(new Interact()) == Result.HET_SUC) Wait(1);   // hết sức thì đứng thở một lát rồi làm tiếp
        if (_sim.PeekInteract() is not { } hint || hint.ActionId != action || hint.Tile != t || Execute(new Interact()) != Result.OK) return false;
        while (_sim.State.NguoiChoi.DangLam != null) Step(default);
        return true;
    }

    /// <summary>Đói thì về bếp nấu món rẻ nhất kho làm được; không có gì để nấu thì xin bà Tơ một bát.</summary>
    protected bool EatWhenHungry()
    {
        if (_sim.Body is not { Hungry: true } || Hand != null) return false;
        TrangThaiCongTrinh? hearth = Finished(Village).FirstOrDefault(c => _data.CongTrinh[c.Loai].NauAn);
        bool canCook = _data.MonAn.Values.Any(d => d.Vao.All(g => _sim.InStock(g.Key) >= g.Value) && _data.Ca.Select(f => f.Mon).Distinct().Sum(_sim.InStock) >= d.Ca);
        if (canCook && hearth != null && FaceTile(Main, _data.CongTrinh[hearth.Loai].DoorAt(hearth.O))
            && _sim.DishesHere()?.Where(d => d.IsReady).OrderBy(Cost).ThenByDescending(d => d.Dish.No).FirstOrDefault() is { } dish) return Execute(new Cook(dish.Dish.Id)) == Result.OK;
        return _sim.State.NguoiChoi.NgayMoiAn != _sim.State.Ngay && _data.DanLang.Values.FirstOrDefault(d => d.MoiAn != null) is { } host
            && MeetPerson(host.Id) && Execute(new AcceptMeal()) == Result.OK;
    }

    /// <summary>Nấu bằng thứ rẻ nhất, vì cá, trứng, khoai là hàng đem bán lấy tiền mua ngói.</summary>
    private int Cost(DishNow d) => d.Dish.Vao.Sum(g => g.Value * _data.Thuyen.ThuMua.GetValueOrDefault(g.Key)) + d.Dish.Ca * 4;

    protected bool FaceTile(string region, Tile t)
    {
        if (Here.VungId != region && !Go(region, Entrance(region))) return false;
        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(Standing, IsPassable);
        Tile[] sides = [.. Paths.Neighbors(t).Where(steps.ContainsKey).OrderBy(n => steps[n])];
        if (sides.Length == 0 || !Go(region, sides[0])) return false;
        Step(new MoveInput(t.X - sides[0].X, t.Y - sides[0].Y));
        return true;
    }

    /// <summary>Tìm người này và đứng trước mặt. Người đang đi thì chờ thêm vài lần.</summary>
    protected bool MeetPerson(string id)
    {
        for (int tries = 0; tries < 5; tries++)
        {
            if (Village.DanLang.FirstOrDefault(p => p.Loai == id) is not { } person || _sim.IsHome(person)) return false;
            if (FaceTile(Main, person.O) && _sim.PeekInteract() is { } hint && hint.VillagerId == id) return true;
        }
        return false;
    }

    /// <summary>Đi ngang qua được. Ô lối đi thì không: chân chạm vào là đã sang vùng khác.</summary>
    protected bool IsPassable(Tile t) => _sim.Map.IsWalkable(t) && !_data.BanDo[Here.BanDo].LoiDi.Any(way => way.O == t);

    /// <summary>Vùng phải sang ngay để tới vùng kia: các vùng khác đều nối qua làng.</summary>
    private string NextRegion(string region) => _data.BanDo[Here.BanDo].LoiDi.Any(way => way.Vung == region) ? region : Main;

    /// <summary>Đã có đường tới vùng này.</summary>
    protected bool CanReach(string region) => region == Main || _data.BanDo[Village.BanDo].LoiDi.Any(way => way.Vung == region && !(_sim.Level < way.MoKhi?.CapLang)
        && (way.MoKhi?.CongTrinh is not { } bridge || Finished(Village).Any(c => c.Loai == bridge)));

    /// <summary>Ô đứng khi vừa bước sang vùng kia.</summary>
    protected Tile Entrance(string region) => _data.BanDo[Here.BanDo].LoiDi.First(way => way.Vung == NextRegion(region)).Toi;

    protected bool Go(string region, Tile goal)
    {
        if (Here.VungId != region)
        {
            if (!CanReach(region)) return false;
            string next = NextRegion(region);
            Go(Here.VungId, _data.BanDo[Here.BanDo].LoiDi.First(way => way.Vung == next).O);
            if (next != region && Here.VungId == next) return Go(region, goal);
            if (Here.VungId != region) return false;
        }
        TrangThaiVung start = Here;
        IReadOnlyDictionary<Tile, int> left = Paths.DistancesFrom(goal, t => t == goal || IsPassable(t));
        int version = _sim.Map.Version;
        while (Here == start && Standing != goal)
        {
            // Trong lúc đi có người vừa đặt móng, hoặc cây vừa mọc lại: tìm đường khác.
            if (version != _sim.Map.Version) (left, version) = (Paths.DistancesFrom(goal, t => t == goal || IsPassable(t)), _sim.Map.Version);
            // Người khác vừa dựng nhà đè lên ô đích thì thôi, không đứng bước mãi vào tường.
            if (!_sim.Map.IsWalkable(goal) && !_data.BanDo[Here.BanDo].LoiDi.Any(way => way.O == goal)) return false;
            if (!left.TryGetValue(Standing, out int distance)) return false;
            WalkTo(Paths.Neighbors(Standing).First(n => left.TryGetValue(n, out int d) && d < distance));
            for (int i = 0; i < (detour - 1) * _data.CanBang.BuocMoiGiay / _data.CanBang.NguoiChoi.TocDo; i++) Step(default);
        }
        if (Here == start) WalkTo(goal);
        return true;
    }

    /// <summary>Đi thẳng tới tâm một ô kề, dừng giữa chừng nếu vừa sang vùng khác.</summary>
    protected void WalkTo(Tile t)
    {
        double close = _data.CanBang.NguoiChoi.TocDo / _data.CanBang.BuocMoiGiay;
        for (TrangThaiVung start = Here; Here == start;)
        {
            double dx = t.X + 0.5 - _sim.State.NguoiChoi.X, dy = t.Y + 0.5 - _sim.State.NguoiChoi.Y;
            MoveInput move = new(Math.Abs(dx) < close ? 0 : Math.Sign(dx), Math.Abs(dy) < close ? 0 : Math.Sign(dy));
            if (move == default || !_sim.Map.IsWalkable(t)) return;
            Step(move);
        }
    }

    /// <summary>Mọi lệnh đều đi qua đây.</summary>
    protected virtual Result Execute(ICommand command) => _sim.Execute(command);

    /// <summary>Mọi bước đều đi qua đây.</summary>
    protected virtual void Step(MoveInput move)
    {
        _sim.Step(move);
        _seconds += 1.0 / _data.CanBang.BuocMoiGiay;
    }

    protected void Wait(double seconds)
    {
        for (int i = 0; i < seconds * _data.CanBang.BuocMoiGiay; i++) Step(default);
    }
}
