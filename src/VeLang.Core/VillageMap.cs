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
    private readonly bool[,] _walkable;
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

    public int Cols { get; }
    public int Rows { get; }

    public bool Contains(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < Cols && t.Y < Rows;

    /// <summary>Nền của mùa này, vì có nền đổi theo mùa.</summary>
    public ODat GroundAt(Tile t) => _ground[t.X, t.Y];

    /// <summary>Tài nguyên chưa chặt, cắt trên ô này.</summary>
    public TaiNguyen? ResourceAt(Tile t) => _resources[t.X, t.Y];

    /// <summary>Tài nguyên có trên bản đồ gốc, dù đã lấy hay chưa.</summary>
    internal TaiNguyen? OriginalResourceAt(Tile t) => _original[t.X, t.Y];

    /// <summary>Ngoài bản đồ thì không đi được.</summary>
    public bool IsWalkable(Tile t) => Contains(t) && _walkable[t.X, t.Y];

    /// <summary>Các nền nhà hoang chưa dọn xong.</summary>
    public IReadOnlyList<Ruin> Ruins => _ruins;

    /// <summary>Nền nhà hoang chưa dọn xong phủ lên ô này.</summary>
    public Ruin? RuinOn(Tile t) => _ruins.Find(r => r.Def.FootprintAt(r.O).Contains(t));

    /// <summary>Công trình có nền phủ lên ô này, kể cả khi đang dựng.</summary>
    public TrangThaiCongTrinh? BuildingOn(Tile t) =>
        _state.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(t));

    /// <summary>Món này trải trên ô này thì khô thành món gì; null nếu đây không phải sân phơi đã xong, hoặc món không cần phơi.</summary>
    internal string? DriesInto(Tile t, string item) =>
        BuildingOn(t) is { } yard && _data.CongTrinh[yard.Loai] is var def && def.IsFinished(yard.DemDaQua) ? def.Phoi?.GetValueOrDefault(item) : null;

    /// <summary>Đi được nếu không tính công trình.</summary>
    internal bool IsOpen(Tile t) => Contains(t) && GroundAt(t).Di && ResourceAt(t)?.Di != false && RuinOn(t) == null;

    /// <summary>Công trình đã xong có ô cửa ở đây. Không bao giờ có hai, vì ô ngay trên cửa thuộc nền của chính công trình đó.</summary>
    internal TrangThaiCongTrinh? BuildingAtDoor(Tile t) =>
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
        // Tài nguyên sống nhờ nền của nó: ruộng nước cạn thì cua cũng đi, có nước lại thì lại về.
        string season = _data.ThoiTiet.SeasonOf(_game.Ngay);
        IReadOnlyList<string> symbols = _data.BanDo[_state.BanDo].Nen;
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
            {
                _ground[x, y] = _data.GroundOf(symbols[y][x], season);
                _resources[x, y] = _original[x, y] is { } resource && resource.Nen == _ground[x, y].Id ? resource : null;
            }
        foreach (TaiNguyenDaLay taken in _state.DaLay) _resources[taken.O.X, taken.O.Y] = null;
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                _walkable[x, y] = IsOpen(new Tile(x, y));
        foreach (TrangThaiCongTrinh c in _state.CongTrinh)
            foreach (Tile t in _data.CongTrinh[c.Loai].BlockedAt(c.O))
                _walkable[t.X, t.Y] = false;
    }
}
