using VeLang.Data;

namespace VeLang.Core;

/// <summary>Đặt, dời và dựng qua đêm, theo phần Đặt nhà và Dời nhà ở mục 3 của MILESTONE_1_PLAN.md.</summary>
internal sealed class BuildingSystem(
    GameData data, GameState game, TrangThaiVung state, VillageMap map, MovementSystem movement, VillageStock stock, VillagerSystem villagers, List<IGameEvent> events)
{
    public Result CheckPlace(string defId, Tile origin)
    {
        CongTrinh def = Buildable(defId);
        Result result = CheckGround(def, origin, moving: null);
        return result == Result.OK && !stock.Has(def.ChiPhi) ? Result.THIEU_VAT_LIEU : result;
    }

    public void Place(string defId, Tile origin)
    {
        CongTrinh def = Buildable(defId);
        stock.Take(def.ChiPhi);
        IReadOnlyDictionary<string, int>? goods = def.Kho == null ? null : new Dictionary<string, int>();
        TrangThaiCongTrinh building = new(game.IdKe++, defId, origin, demDaQua: 0, goods);
        state.CongTrinhList.Add(building);
        OnChanged(building);
    }

    public Result CheckMove(int buildingId, Tile origin)
    {
        TrangThaiCongTrinh building = Movable(buildingId);
        return CheckGround(data.CongTrinh[building.Loai], origin, building);
    }

    /// <summary>Miễn phí, giữ nguyên số đêm đã dựng. Người đang ở trong nhà thì đi theo nhà.</summary>
    public void Move(int buildingId, Tile origin)
    {
        TrangThaiCongTrinh building = Movable(buildingId);
        TrangThaiDanLang[] inside = [.. state.DanLangList.Where(v => IsInside(v, building))];
        building.O = origin;
        foreach (TrangThaiDanLang v in inside) VillagerSystem.PutAt(v, data.CongTrinh[building.Loai].DoorAt(origin));
        OnChanged(building);
    }

    /// <summary>Vật liệu mà các kho của làng còn thiếu để dựng, rỗng nếu đủ.</summary>
    public IReadOnlyDictionary<string, int> Missing(string defId)
    {
        IReadOnlyDictionary<string, int> cost = data.CongTrinh[defId].ChiPhi;
        return new OrderedDictionary<string, int>(data.Mon.Keys
            .Select(item => KeyValuePair.Create(item, cost.GetValueOrDefault(item) - stock.InStock(item)))
            .Where(m => m.Value > 0));
    }

    /// <summary>Công trình đang dựng cao thêm một đêm.</summary>
    public void Night()
    {
        foreach (TrangThaiCongTrinh c in state.CongTrinhList)
        {
            if (data.CongTrinh[c.Loai].IsFinished(c.DemDaQua)) continue;
            c.DemDaQua++;
            OnChanged(c);
        }
    }

    private void OnChanged(TrangThaiCongTrinh c)
    {
        map.Refresh();
        events.Add(new BuildingChanged(c.Id, data.CongTrinh[c.Loai].Hinh[c.DemDaQua]));
    }

    /// <summary>Mọi luật trừ vật liệu, dừng ở lỗi đầu tiên. Khi dời thì bỏ qua chính công trình đang dời.</summary>
    private Result CheckGround(CongTrinh def, Tile origin, TrangThaiCongTrinh? moving)
    {
        Tile[] ground = [.. def.FootprintAt(origin)];
        if (!ground.All(map.Contains)) return Result.NGOAI_BAN_DO;
        if (!ground.All(t => map.GroundAt(t).Xay)) return Result.O_KHONG_XAY_DUOC;

        TrangThaiCongTrinh[] others = [.. state.CongTrinh.Where(c => c != moving)];
        HashSet<Tile> blocked = [.. others.SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O))];
        Tile[] people = [.. state.DanLang.Where(v => !IsInside(v, moving)).SelectMany(v => (Tile[])[v.O, v.OToi])];
        HashSet<Tile> inTheWay = [.. blocked, .. state.Dong.Select(d => d.O), .. movement.TouchedTiles(), .. people];
        if (ground.Any(t => inTheWay.Contains(t) || map.ResourceAt(t) != null)) return Result.VUONG;

        // Đặt thử, rồi xem từ lối vào làng còn đi tới được mọi nơi cần tới hay không.
        blocked.UnionWith(ground);
        BanDo village = data.BanDo[state.BanDo];
        IReadOnlyDictionary<Tile, int> reached = Paths.DistancesFrom(village.LoiVao, t => map.IsOpen(t) && !blocked.Contains(t));
        IEnumerable<Tile> places =
        [
            .. others.Select(c => data.CongTrinh[c.Loai].DoorAt(c.O)), def.DoorAt(origin), village.DiemNghi, movement.StandingTile(), .. people,
            .. village.LoiDi.Select(way => way.O), .. data.ArrivalTiles(village),
        ];
        return places.All(reached.ContainsKey) ? Result.OK : Result.CHAN_DUONG;
    }

    private bool IsInside(TrangThaiDanLang v, TrangThaiCongTrinh? house) => v.Nha == house?.Id && villagers.IsHome(v);

    private CongTrinh Buildable(string defId) =>
        data.CanBang.DungDuoc.Contains(defId)
            ? data.CongTrinh[defId]
            : throw new ArgumentException($"\"{defId}\" không có trong dung_duoc.", nameof(defId));

    private TrangThaiCongTrinh Movable(int buildingId)
    {
        TrangThaiCongTrinh building = state.CongTrinhList.Find(c => c.Id == buildingId)
            ?? throw new ArgumentException($"Không có công trình {buildingId}.", nameof(buildingId));
        Buildable(building.Loai);
        return building;
    }
}
