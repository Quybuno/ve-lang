using VeLang.Data;

namespace VeLang.Core;

/// <summary>Đặt, dời và dựng qua đêm, theo phần Đặt nhà và Dời nhà ở mục 3 của MILESTONE_1_PLAN.md.</summary>
internal sealed class BuildingSystem(
    GameData data, GameState game, TrangThaiVung state, VillageMap map, AccessSystem access, MovementSystem movement, VillageStock stock, LevelSystem levels, HelpSystem help, VillagerSystem villagers, List<IGameEvent> events)
{
    public Result CheckPlace(string defId, Tile origin)
    {
        CongTrinh def = Buildable(defId);
        if (def.CapLang > levels.LevelOf(state.LangId)) return Result.CHUA_DU_CAP;
        if (def.ChoNgu && game.VungList.Any(v => v.CongTrinhList.Any(c => c.Chu == null && data.CongTrinh[c.Loai].ChoNgu))) return Result.DA_CO_NHA;
        if (IsOnPlot(def, origin)) return Result.VUONG;
        Result result = CheckGround(def, origin, moving: null);
        return result == Result.OK && !stock.Has(CostOf(def)) ? Result.THIEU_VAT_LIEU : result;
    }

    public void Place(string defId, Tile origin)
    {
        CongTrinh def = Buildable(defId);
        stock.Take(CostOf(def));
        IReadOnlyDictionary<string, int>? goods = def.Kho == null ? null : new Dictionary<string, int>();
        TrangThaiCongTrinh building = new(game.IdKe++, defId, origin, demDaQua: 0, goods);
        state.CongTrinhList.Add(building);
        OnChanged(building);
    }

    /// <summary>Đặt một món đồ dựng xong ngay ở chỗ hợp lệ gần nhất. Ưu tiên chỗ nhìn thấy rõ, rồi tới chỗ chừa lối quanh nhà cửa.</summary>
    /// <param name="keepClear">Những ô không đặt lên.</param>
    /// <returns>Null khi cả vùng không còn chỗ nào.</returns>
    public TrangThaiCongTrinh? PlaceNear(string defId, Tile anchor, Func<Tile, bool> keepClear)
    {
        CongTrinh def = data.CongTrinh[defId];
        HashSet<Tile> beside = [.. state.CongTrinhList.SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O)).SelectMany(t => ChoreSystem.Around(t, 1))];
        Tile[] spots = [.. new TileSize(map.Cols, map.Rows).TilesFrom(new Tile(0, 0))
            .Where(t => !IsOnPlot(def, t) && !def.FootprintAt(t).Any(keepClear))
            .OrderBy(t => Math.Pow(t.X + def.KichThuoc.Cols / 2.0 - anchor.X - 0.5, 2) + Math.Pow(t.Y + def.KichThuoc.Rows / 2.0 - anchor.Y - 0.5, 2)).ThenBy(t => t.Y).ThenBy(t => t.X)];
        foreach ((bool seen, bool roomy) in ((bool, bool)[])[(true, true), (true, false), (false, true), (false, false)])
            foreach (Tile origin in spots)
            {
                if (seen && def.FootprintAt(origin).Any(IsHidden) || roomy && def.FootprintAt(origin).Any(beside.Contains) || CheckGround(def, origin, moving: null) != Result.OK) continue;
                TrangThaiCongTrinh building = new(game.IdKe++, defId, origin, demDaQua: def.SoDem);
                state.CongTrinhList.Add(building);
                OnChanged(building);
                return building;
            }
        return null;
    }

    /// <summary>Món đồ thấp đứng ở ô này bị che: nhà hay vách ngay hàng dưới, hoặc tán cây cao ba ô ở hai hàng dưới.</summary>
    private bool IsHidden(Tile t) => !map.IsWalkable(new Tile(t.X, t.Y + 1))
        || new TileSize(3, 2).TilesFrom(new Tile(t.X - 1, t.Y + 1)).Any(below => map.Contains(below) && map.ResourceAt(below)?.Di == false);

    /// <summary>Người chơi máy đặt móng trên đất riêng. Vật liệu do họ tự trả, và không xét cấp làng.</summary>
    public bool FitsFor(string defId, Tile origin) => CheckGround(Buildable(defId), origin, moving: null) == Result.OK;

    /// <summary>Chỉ gọi khi <see cref="FitsFor"/>.</summary>
    public TrangThaiCongTrinh PlaceFor(string owner, string defId, Tile origin)
    {
        TrangThaiCongTrinh building = new(game.IdKe++, defId, origin, demDaQua: 0, chu: owner);
        state.CongTrinhList.Add(building);
        OnChanged(building);
        return building;
    }

    /// <summary>Đóng đục một lần. Đủ công thì công trình cao thêm một nấc ngay, không phải chờ qua đêm.</summary>
    public void Hammer(TrangThaiCongTrinh c)
    {
        CongTrinh def = data.CongTrinh[c.Loai];
        c.Cong = (c.Cong ?? 0) + 1;
        if (c.Cong < data.BanChoi.CongMoiNac) return;
        c.Cong = null;
        c.DemDaQua++;
        OnChanged(c);
        if (def.KetTruyen && def.IsFinished(c.DemDaQua)) events.Add(new StoryCompleted(def.Id));
    }

    public Result CheckMove(int buildingId, Tile origin, bool turned = false)
    {
        TrangThaiCongTrinh building = Movable(buildingId);
        CongTrinh def = data.CongTrinh[KindAfter(building, turned)];
        return IsOnPlot(def, origin) ? Result.VUONG : CheckGround(def, origin, building);
    }

    private bool IsOnPlot(CongTrinh def, Tile origin) => def.FootprintAt(origin).Any(t => game.IsOnPlot(data, state, t));

    /// <summary>Miễn phí, giữ nguyên số đêm đã dựng. Người đang ở trong nhà thì đi theo nhà.</summary>
    public void Move(int buildingId, Tile origin, bool turned = false)
    {
        TrangThaiCongTrinh building = Movable(buildingId);
        building.Loai = KindAfter(building, turned);
        TrangThaiDanLang[] inside = [.. state.DanLangList.Where(v => IsInside(v, building))];
        building.O = origin;
        foreach (TrangThaiDanLang v in inside) VillagerSystem.PutAt(v, data.CongTrinh[building.Loai].DoorAt(origin));
        OnChanged(building);
    }

    private string KindAfter(TrangThaiCongTrinh building, bool turned) => !turned ? building.Loai
        : data.CongTrinh[building.Loai].Xoay ?? throw new ArgumentException($"\"{building.Loai}\" không xoay được.", nameof(turned));

    /// <summary>Vật liệu mà các kho của làng còn thiếu để dựng, rỗng nếu đủ.</summary>
    public IReadOnlyDictionary<string, int> Missing(string defId)
    {
        IReadOnlyDictionary<string, int> cost = data.CongTrinh[defId].ChiPhi;
        return new OrderedDictionary<string, int>(data.Mon.Keys
            .Select(item => KeyValuePair.Create(item, cost.GetValueOrDefault(item) - stock.InStock(item)))
            .Where(m => m.Value > 0));
    }

    /// <summary>Công trình đang dựng cao thêm một đêm. Có người giúp thì bỏ qua những đêm cuối, nên vẫn thấy nhà cao dần.</summary>
    /// <param name="villageOnly">Người giúp đóng thêm một đêm thì chỉ đóng công trình của làng.</param>
    public void Night(bool villageOnly = false)
    {
        foreach (TrangThaiCongTrinh c in state.CongTrinhList)
        {
            if (villageOnly && c.Chu != null) continue;
            CongTrinh def = data.CongTrinh[c.Loai];
            if (def.IsFinished(c.DemDaQua)) continue;
            c.DemDaQua = c.DemDaQua + 1 >= help.NightsToBuild(def, state.LangId) ? def.SoDem : c.DemDaQua + 1;
            c.Cong = null;
            OnChanged(c);
            if (def.KetTruyen && def.IsFinished(c.DemDaQua)) events.Add(new StoryCompleted(def.Id));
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
        if (!data.BanDo[state.BanDo].DungNha) return Result.VUNG_KHONG_DUNG_NHA;
        Tile[] ground = [.. def.FootprintAt(origin)];
        if (!ground.All(map.Contains)) return Result.NGOAI_BAN_DO;
        if (def.TrongNha != map.IsIndoors) return Result.O_KHONG_XAY_DUOC;
        if (ground.Any(map.IsSealed)) return Result.CHUA_CO_GIAN;
        if (def.Gian != null && ground.Any(t => map.GroundAt(t).Gian != def.Gian)) return Result.SAI_GIAN;
        if (!ground.All(t => def.FitsOn(map.GroundAt(t)))) return Result.O_KHONG_XAY_DUOC;
        if (def.BacCau && !(data.BridgeSpot(state.BanDo, def.Id) == origin)) return Result.SAI_CHO_CAU;

        IEnumerable<Tile> blocked = state.CongTrinh.Where(c => c != moving).SelectMany(c => data.CongTrinh[c.Loai].FootprintAt(c.O));
        Tile[] people = [.. state.DanLang.Where(v => !IsInside(v, moving)).SelectMany(v => (Tile[])[v.O, v.OToi])];
        // Đồ đem về nhà lúc người chơi ở ngoài sân: chỗ họ đứng không phải một ô trong nhà.
        bool away = map.IsIndoors && game.NguoiChoi.VungId != state.VungId;
        HashSet<Tile> inTheWay = [.. blocked, .. state.Dong.Select(d => d.O), .. away ? [] : movement.TouchedTiles(), .. people];
        if (ground.Any(t => inTheWay.Contains(t) || map.ResourceAt(t) != null || map.RuinOn(t) != null || map.IsHut(t))) return Result.VUONG;

        if (CoversBridgeApproach(def, origin)) return Result.CHAN_DUONG;

        return access.StaysOpen(def.BlockedAt(origin), [.. def.Rao ? (Tile[])[] : [def.AccessAt(origin)], .. away ? (Tile[])[] : [movement.StandingTile()], .. people], moving) ? Result.OK : Result.CHAN_DUONG;
    }

    /// <summary>Cầu chỉ bắc được một chỗ, nên chỗ bước lên phải chừa từ trước: đè lên thì sau này không bắc được.</summary>
    private bool CoversBridgeApproach(CongTrinh def, Tile origin) => data.CongTrinh.Values.Any(bridge => bridge.BacCau && bridge.Id != def.Id
        && data.BridgeSpot(state.BanDo, bridge.Id) is { } spot && def.BlockedAt(origin).Contains(bridge.AccessAt(spot)));

    private bool IsInside(TrangThaiDanLang v, TrangThaiCongTrinh? house) => v.Nha == house?.Id && villagers.IsHome(v);

    /// <summary>Giá dựng: thiếu giá chính mà có đủ giá thay thế thì trả bằng giá thay thế.</summary>
    private IReadOnlyDictionary<string, int> CostOf(CongTrinh def) =>
        def.ChiPhiKhac is { } other && !stock.Has(def.ChiPhi) && stock.Has(other) ? other : def.ChiPhi;

    private CongTrinh Buildable(string defId) =>
        data.CanBang.DungDuoc.Contains(data.ListedAs(defId)) || data.CanBang.NhaMinh?.Do?.Contains(defId) == true
            ? data.CongTrinh[defId]
            : throw new ArgumentException($"\"{defId}\" không có trong dung_duoc.", nameof(defId));

    private TrangThaiCongTrinh Movable(int buildingId)
    {
        TrangThaiCongTrinh building = state.CongTrinhList.Find(c => c.Id == buildingId && c.Chu == null)
            ?? throw new ArgumentException($"Không có công trình {buildingId}.", nameof(buildingId));
        return data.CanMove(building.Loai) ? building : throw new ArgumentException($"\"{building.Loai}\" không dời được.", nameof(buildingId));
    }
}
