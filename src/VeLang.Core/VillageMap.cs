using VeLang.Data;

namespace VeLang.Core;

/// <summary>Bản đồ của một vùng ở thời điểm hiện tại: nền, tài nguyên còn lại và chỗ đi được. Suy từ dữ liệu và trạng thái, không lưu.</summary>
public sealed class VillageMap
{
    private readonly GameData _data;
    private readonly GameState _game;
    private readonly TrangThaiVung _state;
    private readonly ODat[,] _ground;
    private readonly TaiNguyen?[,] _original, _resources;
    private readonly bool[,] _walkable, _irrigated, _ruined, _hut;
    private readonly TrangThaiCongTrinh?[,] _buildings;
    private readonly List<Ruin> _ruins = [];

    internal VillageMap(GameData data, GameState game, TrangThaiVung state)
    {
        _data = data;
        _game = game;
        _state = state;
        BanDo map = data.BanDo[state.BanDo];
        (Cols, Rows) = (map.KichThuoc.Cols, map.KichThuoc.Rows);
        _ground = new ODat[Cols, Rows];
        _original = new TaiNguyen?[Cols, Rows];
        _resources = new TaiNguyen?[Cols, Rows];
        _walkable = new bool[Cols, Rows];
        _irrigated = new bool[Cols, Rows];
        _ruined = new bool[Cols, Rows];
        _hut = new bool[Cols, Rows];
        _buildings = new TrangThaiCongTrinh?[Cols, Rows];

        for (int y = 0; y < Rows; y++)
        {
            for (int x = 0; x < Cols; x++)
            {
                char symbol = map.Nen[y][x];
                _original[x, y] = data.TaiNguyen.Values.FirstOrDefault(t => t.KyHieu == symbol);
            }
        }
        Refresh();
    }

    /// <summary>Tăng mỗi khi chỗ đi được hoặc tài nguyên có thể đã đổi, để biết đường đã tính còn đúng không.</summary>
    internal int Version { get; private set; }

    /// <summary>Chỉ tăng khi chỗ đi được đổi. Cắt một bụi cỏ thì mọi đường đã tính vẫn đúng, khỏi tìm lại cho cả đám đông.</summary>
    internal int WalkVersion { get; private set; }

    public int Cols { get; }
    public int Rows { get; }

    public bool Contains(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < Cols && t.Y < Rows;

    /// <summary>Nền của mùa này, vì có nền đổi theo mùa.</summary>
    public ODat GroundAt(Tile t) => _ground[t.X, t.Y];

    /// <summary>Tài nguyên chưa chặt, cắt trên ô này.</summary>
    public TaiNguyen? ResourceAt(Tile t) => _resources[t.X, t.Y];

    /// <summary>Tài nguyên có trên bản đồ gốc, dù đã lấy hay chưa.</summary>
    public TaiNguyen? OriginalResourceAt(Tile t) => _original[t.X, t.Y];

    /// <summary>Bản đồ này có tài nguyên ấy ở đâu đó.</summary>
    internal bool HasOriginal(TaiNguyen resource) => _original.Cast<TaiNguyen?>().Contains(resource);

    /// <summary>Ngoài bản đồ thì không đi được.</summary>
    public bool IsWalkable(Tile t) => Contains(t) && _walkable[t.X, t.Y];

    /// <summary>Các nền nhà hoang chưa dọn xong.</summary>
    public IReadOnlyList<Ruin> Ruins => _ruins;

    /// <summary>Nền nhà hoang chưa dọn xong phủ lên ô này.</summary>
    public Ruin? RuinOn(Tile t) => _ruins.Find(r => t.X >= r.O.X && t.X < r.O.X + r.Def.KichThuoc.Cols && t.Y >= r.O.Y && t.Y < r.O.Y + r.Def.KichThuoc.Rows);

    /// <summary>Công trình có nền phủ lên ô này, kể cả khi đang dựng.</summary>
    public TrangThaiCongTrinh? BuildingOn(Tile t) =>
        Contains(t) ? _buildings[t.X, t.Y] : null;

    /// <summary>Đi trên ô này nhanh gấp mấy lần đất thường.</summary>
    public double SpeedAt(Tile t) => BuildingOn(t) is { } road ? _data.CongTrinh[road.Loai].DiNhanh : 1;

    /// <summary>Có mương đưa nước tới, nên khỏi tưới.</summary>
    public bool IsIrrigated(Tile t) => _irrigated[t.X, t.Y];

    /// <summary>Món này trải trên ô này thì khô thành món gì; null nếu đây không phải sân phơi đã xong, hoặc món không cần phơi.</summary>
    internal string? DriesInto(Tile t, string item) =>
        BuildingOn(t) is { } yard && _data.CongTrinh[yard.Loai] is var def && def.IsFinished(yard.DemDaQua) ? def.Phoi?.GetValueOrDefault(item) : null;

    /// <summary>Đi được nếu không tính công trình.</summary>
    internal bool IsOpen(Tile t) => Contains(t) && IsClear(t);

    /// <summary>Bản đồ này là bên trong nhà.</summary>
    public bool IsIndoors => _data.BanDo[_state.BanDo].TrongNha;

    /// <summary>Ô thuộc một gian chưa dựng, nên còn bị vách ngăn.</summary>
    internal bool IsSealed(Tile t) => GroundAt(t).Gian is { } room && _game.Nha?.Gian.Contains(room) != true;

    /// <summary>Công trình dùng được từ ô này: đứng ở ô cửa, hoặc quay mặt vào món đồ trong nhà.</summary>
    internal TrangThaiCongTrinh? UsableAt(Tile t) =>
        BuildingAtDoor(t) ?? (BuildingOn(t) is { } c && _data.CongTrinh[c.Loai].TrongNha ? c : null);

    /// <summary>Lều tạm đang dựng trên ô này.</summary>
    public bool IsHut(Tile t) => Contains(t) && _hut[t.X, t.Y];

    /// <summary>Các lều đang còn người ở.</summary>
    public IEnumerable<LeuCoSan> Huts => _data.CanBang.LangSong == null ? [] : _data.BanDo[_state.BanDo].Leu.Where(hut =>
        hut.Nguoi.Any(person => !_game.VungList.Exists(r => r.DanLangList.Exists(v => v.Loai == person)))
        && !_state.CongTrinhList.Exists(c => FootprintOf(c).Overlaps(HutTiles(hut.O))));

    private static IEnumerable<Tile> HutTiles(Tile o) => new TileSize(3, 2).TilesFrom(o);

    private HashSet<Tile> FootprintOf(TrangThaiCongTrinh c) => [.. _data.CongTrinh[c.Loai].KichThuoc.TilesFrom(c.O)];

    private bool IsClear(Tile t) => !_hut[t.X, t.Y] && !IsSealed(t) && (GroundAt(t).Di || IsBridge(t)) && ResourceAt(t)?.Di != false && !_ruined[t.X, t.Y];

    /// <summary>Công trình đã xong có ô cửa ở đây. Không bao giờ có hai, vì ô ngay trên cửa thuộc nền của chính công trình đó.</summary>
    public TrangThaiCongTrinh? BuildingAtDoor(Tile t) =>
        _state.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai] is { Cua: not null } def && def.IsFinished(c.DemDaQua) && def.DoorAt(c.O) == t);

    /// <summary>Gọi sau khi công trình, <c>da_lay</c>, <c>nen_hoang</c> hoặc mùa thay đổi.</summary>
    internal void Refresh()
    {
        Version++;
        _ruins.Clear();
        foreach (NenCoSan placed in _data.BanDo[_state.BanDo].NenHoang)
        {
            NenHoang def = _data.NenHoang[placed.Loai];
            TienDoNen? progress = _state.NenHoang.FirstOrDefault(n => n.O == placed.O);
            if (progress == null || progress.Lop < def.Lop.Count) _ruins.Add(new Ruin(def, placed.O, placed.DoCu, progress?.Lop ?? 0, progress?.Nhat ?? 0));
        }
        Array.Clear(_hut);
        foreach (Tile t in Huts.SelectMany(hut => HutTiles(hut.O)).Where(Contains)) _hut[t.X, t.Y] = true;
        Array.Clear(_ruined);
        foreach (Tile t in _ruins.SelectMany(r => r.Def.FootprintAt(r.O))) _ruined[t.X, t.Y] = true;
        // Tài nguyên sống nhờ nền của nó: ruộng nước cạn thì cua cũng đi, có nước lại thì lại về.
        string season = _data.ThoiTiet.SeasonOf(_game.Ngay);
        IReadOnlyList<string> symbols = _data.BanDo[_state.BanDo].Nen;
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
            {
                _ground[x, y] = _data.GroundOf(symbols[y][x], season);
                _resources[x, y] = _original[x, y] is { } resource && resource.Nen == _ground[x, y].Id && (resource.Mua == null || resource.Mua.Contains(season)) ? resource : null;
            }
        foreach (TaiNguyenDaLay taken in _state.DaLay) _resources[taken.O.X, taken.O.Y] = null;
        Array.Clear(_buildings);
        foreach (TrangThaiCongTrinh c in _state.CongTrinh)
            foreach (Tile t in _data.CongTrinh[c.Loai].FootprintAt(c.O)) _buildings[t.X, t.Y] = c;
        bool[,] before = (bool[,])_walkable.Clone();
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                _walkable[x, y] = IsClear(new Tile(x, y));
        foreach (TrangThaiCongTrinh c in _state.CongTrinh)
            foreach (Tile t in _data.CongTrinh[c.Loai].BlockedAt(c.O)) _walkable[t.X, t.Y] = false;
        bool changed = false;
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                changed |= before[x, y] != _walkable[x, y];
        if (changed) WalkVersion++;
        Irrigate();
    }

    /// <summary>Nước chảy từ sông, ao, giếng, ruộng ngập vào các ô mương kề nhau, rồi thấm sang ruộng hai bên.</summary>
    private void Irrigate()
    {
        Array.Clear(_irrigated);
        Dictionary<Tile, int> ditches = _state.CongTrinh.Where(c => _data.CongTrinh[c.Loai] is { DanNuoc: not null } def && def.IsFinished(c.DemDaQua))
            .SelectMany(c => _data.CongTrinh[c.Loai].FootprintAt(c.O).Select(t => (t, _data.CongTrinh[c.Loai].DanNuoc!.Value))).ToDictionary();
        Queue<Tile> flow = new(ditches.Keys.Where(t => Paths.Neighbors(t).Any(HasWater)));
        HashSet<Tile> filled = [.. flow];
        while (flow.TryDequeue(out Tile t))
        {
            int range = ditches[t];
            foreach (Tile near in new TileSize(2 * range + 1, 2 * range + 1).TilesFrom(new Tile(t.X - range, t.Y - range)).Where(Contains)) _irrigated[near.X, near.Y] = true;
            foreach (Tile next in Paths.Neighbors(t))
                if (ditches.ContainsKey(next) && filled.Add(next)) flow.Enqueue(next);
        }
    }

    /// <summary>Có cầu đã xong bắc qua ô này.</summary>
    private bool IsBridge(Tile t) => BuildingOn(t) is { } bridge && _data.CongTrinh[bridge.Loai] is { BacCau: true } def && def.IsFinished(bridge.DemDaQua);

    /// <summary>Ô này cho nước vào mương được: sông, ruộng đang ngập, giếng, ao, chum.</summary>
    public bool HasWater(Tile t) => Contains(t)
        && (GroundAt(t) is { Cau: true } or { Ngap: true } || BuildingOn(t) is { } well && _data.CongTrinh[well.Loai] is { Nuoc: not null } def && def.IsFinished(well.DemDaQua));
}
