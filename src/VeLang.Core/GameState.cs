using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Trạng thái của một làng, cùng cấu trúc với bản lưu ở mục 7 của MILESTONE_1_PLAN.md.
/// Bên ngoài lõi chỉ đọc được; các phần khác của bản lưu thêm dần theo đầu việc.
/// </summary>
public sealed class GameState
{
    internal readonly List<TrangThaiCongTrinh> CongTrinhList = [];
    internal readonly List<Tile> DaLayList = [];

    internal GameState(string langId, string vungId, string banDo, TrangThaiNguoiChoi nguoiChoi)
    {
        LangId = langId;
        VungId = vungId;
        BanDo = banDo;
        NguoiChoi = nguoiChoi;
    }

    public string LangId { get; }
    public string VungId { get; }
    public string BanDo { get; }

    /// <summary>Số id sẽ cấp tiếp theo cho công trình, đống hàng, vật nuôi.</summary>
    public int IdKe { get; internal set; } = 1;

    public TrangThaiNguoiChoi NguoiChoi { get; }
    public IReadOnlyList<TrangThaiCongTrinh> CongTrinh => CongTrinhList;

    /// <summary>Các ô tài nguyên đã chặt, cắt.</summary>
    public IReadOnlyList<Tile> DaLay => DaLayList;
}

public enum Huong { Len, Phai, Xuong, Trai }

/// <summary><c>X</c>, <c>Y</c> là tâm hộp va chạm ở chân, tính bằng ô.</summary>
public sealed class TrangThaiNguoiChoi
{
    internal TrangThaiNguoiChoi(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; internal set; }
    public double Y { get; internal set; }
    public Huong Huong { get; internal set; } = Huong.Xuong;
}

public sealed class TrangThaiCongTrinh
{
    internal TrangThaiCongTrinh(int id, string loai, Tile o, int demDaQua)
    {
        Id = id;
        Loai = loai;
        O = o;
        DemDaQua = demDaQua;
    }

    public int Id { get; }
    public string Loai { get; }
    public Tile O { get; internal set; }
    public int DemDaQua { get; internal set; }
}
