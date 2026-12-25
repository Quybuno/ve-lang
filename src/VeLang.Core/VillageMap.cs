using VeLang.Data;

namespace VeLang.Core;

/// <summary>Bản đồ của một vùng ở thời điểm hiện tại: nền, tài nguyên còn lại và chỗ đi được. Suy từ dữ liệu và trạng thái, không lưu.</summary>
public sealed class VillageMap
{
    private readonly GameData _data;
    private readonly TrangThaiVung _state;
    private readonly ODat[,] _ground;
    private readonly TaiNguyen?[,] _original, _resources;
    private readonly bool[,] _walkable;

    internal VillageMap(GameData data, TrangThaiVung state)
    {
        _data = data;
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
                _ground[x, y] = _original[x, y] is { } resource ? data.ODat[resource.Nen] : data.ODat.Values.First(o => o.KyHieu == symbol);
            }
        }
        Refresh();
    }

    public int Cols { get; }
    public int Rows { get; }

    public bool Contains(Tile t) => t.X >= 0 && t.Y >= 0 && t.X < Cols && t.Y < Rows;
    public ODat GroundAt(Tile t) => _ground[t.X, t.Y];

    /// <summary>Tài nguyên chưa chặt, cắt trên ô này.</summary>
    public TaiNguyen? ResourceAt(Tile t) => _resources[t.X, t.Y];

    /// <summary>Tài nguyên có trên bản đồ gốc, dù đã lấy hay chưa.</summary>
    internal TaiNguyen? OriginalResourceAt(Tile t) => _original[t.X, t.Y];

    /// <summary>Ngoài bản đồ thì không đi được.</summary>
    public bool IsWalkable(Tile t) => Contains(t) && _walkable[t.X, t.Y];

    /// <summary>Công trình có nền phủ lên ô này, kể cả khi đang dựng.</summary>
    public TrangThaiCongTrinh? BuildingOn(Tile t) =>
        _state.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(t));

    /// <summary>Đi được nếu không tính công trình.</summary>
    internal bool IsOpen(Tile t) => Contains(t) && GroundAt(t).Di && ResourceAt(t)?.Di != false;

    /// <summary>Công trình đã xong có ô cửa ở đây. Không bao giờ có hai, vì ô ngay trên cửa thuộc nền của chính công trình đó.</summary>
    internal TrangThaiCongTrinh? BuildingAtDoor(Tile t) =>
        _state.CongTrinh.FirstOrDefault(c => _data.CongTrinh[c.Loai] is var def && def.IsFinished(c.DemDaQua) && def.DoorAt(c.O) == t);

    /// <summary>Gọi sau khi công trình hoặc <c>da_lay</c> thay đổi.</summary>
    internal void Refresh()
    {
        Array.Copy(_original, _resources, _original.Length);
        foreach (TaiNguyenDaLay taken in _state.DaLay) _resources[taken.O.X, taken.O.Y] = null;
        for (int y = 0; y < Rows; y++)
            for (int x = 0; x < Cols; x++)
                _walkable[x, y] = IsOpen(new Tile(x, y));
        foreach (TrangThaiCongTrinh c in _state.CongTrinh)
            foreach (Tile t in _data.CongTrinh[c.Loai].FootprintAt(c.O))
                _walkable[t.X, t.Y] = false;
    }
}
