using System.Text.Json.Serialization;
using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Trạng thái của cả ván chơi, cùng cấu trúc với bản lưu ở mục 5 của MILESTONE_2_PLAN.md. Bên ngoài lõi chỉ đọc được.
/// </summary>
/// <remarks>
/// Lớp persistence dựng lại trạng thái qua hàm dựng của từng lớp trong tệp này: mỗi tham số là một khóa của bản lưu
/// và trùng tên với một thuộc tính. Thêm trạng thái mới thì phải thêm cả hai, và nâng <c>phien_ban</c>.
/// </remarks>
public sealed class GameState(
    int ngay, int buocTrongNgay, int idKe, int xu, IReadOnlyList<string> doCuDaTrao, IReadOnlyList<string> congCu, NhanVat nhanVat, TrangThaiNguoiChoi nguoiChoi, IReadOnlyList<TrangThaiVung> vung,
    IReadOnlyList<MucGiu> giuLai, IReadOnlyList<ThanThiet> thanThiet, IReadOnlyList<TrangThaiBanChoi>? banChoi = null,
    string? maLang = null, IReadOnlyList<string>? quaDaMo = null, IReadOnlyList<DaGopHoi>? gopHoi = null, IReadOnlyList<DaDanLoiNho>? loiNho = null,
    IReadOnlyList<DaNgheChuyen>? chuyenDaNghe = null, DangKe? dangKe = null, IReadOnlyList<SoViec>? soViec = null, TrangThaiNha? nha = null, TrangThaiLangSong? langSong = null,
    IReadOnlyList<DaCau>? soCa = null, TrangThaiPho? pho = null, IReadOnlyList<CanMon>? canMon = null, IReadOnlyList<DaBan>? daBan = null)
{
    internal readonly List<DaBan> DaBanList = [.. daBan ?? []];

    /// <summary>Đã bán bao nhiêu ở mỗi chỗ, để tính hạn mua của phiên. Null khi chưa bán gì.</summary>
    public IReadOnlyList<DaBan>? DaBan => DaBanList.Count == 0 ? null : DaBanList;

    internal readonly List<CanMon> CanMonList = [.. canMon ?? []];

    /// <summary>Độ mòn của các cần đã dùng. Null khi chưa cần nào mòn.</summary>
    public IReadOnlyList<CanMon>? CanMon => CanMonList.Count == 0 ? null : CanMonList;
    internal readonly List<string> DoCuDaTraoList = [.. doCuDaTrao];
    internal readonly List<string> CongCuList = [.. congCu];
    internal readonly List<MucGiu> GiuLaiList = [.. giuLai];
    internal readonly List<ThanThiet> ThanThietList = [.. thanThiet];
    internal readonly List<TrangThaiVung> VungList = [.. vung];
    internal readonly List<TrangThaiBanChoi> BanChoiList = [.. banChoi ?? []];
    internal readonly List<string> QuaDaMoList = [.. quaDaMo ?? []];
    internal readonly List<DaGopHoi> GopHoiList = [.. gopHoi ?? []];
    internal readonly List<DaDanLoiNho> LoiNhoList = [.. loiNho ?? []];
    internal readonly List<DaNgheChuyen> ChuyenDaNgheList = [.. chuyenDaNghe ?? []];
    internal readonly List<SoViec> SoViecList = [.. soViec ?? []];
    internal readonly List<DaCau> SoCaList = [.. soCa ?? []];

    /// <summary>Sổ cá của người chơi, theo thứ tự loài câu được lần đầu. Null khi chưa câu con nào.</summary>
    public IReadOnlyList<DaCau>? SoCa => SoCaList.Count == 0 ? null : SoCaList;

    /// <summary>Các gian nhà mình và thứ đang dựng thêm. Null khi chưa dựng thêm gì.</summary>
    public TrangThaiNha? Nha { get; internal set; } = nha;

    /// <summary>Giỏ hàng, lều, thẻ công, chuyện trong ngày. Null khi bản game không bật làng tự sống.</summary>
    public TrangThaiLangSong? LangSong { get; internal set; } = langSong;

    /// <summary>Đếm từ 1.</summary>
    public int Ngay { get; internal set; } = ngay;

    /// <summary>Số bước đã qua kể từ <c>gio_day</c>.</summary>
    public int BuocTrongNgay { get; internal set; } = buocTrongNgay;

    /// <summary>Số id sẽ cấp tiếp theo cho công trình, đống hàng, vật nuôi. Id không trùng giữa các vùng.</summary>
    public int IdKe { get; internal set; } = idKe;

    /// <summary>Tiền của cả làng.</summary>
    public int Xu { get; internal set; } = xu;

    /// <summary>Đồ cũ dưới nền nhà hoang đã đưa cho người muốn xem, theo thứ tự đã đưa.</summary>
    public IReadOnlyList<string> DoCuDaTrao => DoCuDaTraoList;

    /// <summary>Công cụ dân làng đã tặng. Thứ có sẵn từ đầu thì không ghi ở đây.</summary>
    public IReadOnlyList<string> CongCu => CongCuList;

    /// <summary>Mức để dành người chơi đã chỉnh. Món không ghi ở đây thì theo <c>giu_lai</c> trong <c>can_bang.json</c>.</summary>
    public IReadOnlyList<MucGiu> GiuLai => GiuLaiList;

    /// <summary>Những người đã từng được tặng quà.</summary>
    public IReadOnlyList<ThanThiet> ThanThiet => ThanThietList;

    /// <summary>Tên và dáng vẻ người chơi đã chọn.</summary>
    public NhanVat NhanVat { get; internal set; } = nhanVat;

    public TrangThaiNguoiChoi NguoiChoi { get; } = nguoiChoi;

    /// <summary>Mọi vùng của mọi làng đã có trong ván này.</summary>
    public IReadOnlyList<TrangThaiVung> Vung => VungList;

    /// <summary>Những người chơi máy cùng chơi trong ván này. Null khi chơi một mình, nên bản lưu của ván một mình không có khóa này.</summary>
    public IReadOnlyList<TrangThaiBanChoi>? BanChoi => BanChoiList.Count == 0 ? null : BanChoiList;

    /// <summary>Mã để quà bạn gửi về đúng làng này. Null khi chưa đưa làng cho ai lần nào.</summary>
    public string? MaLang { get; internal set; } = maLang;

    /// <summary>Mã các gói quà đã mở, để một gói không mở được hai lần. Null khi chưa mở gói nào.</summary>
    public IReadOnlyList<string>? QuaDaMo => QuaDaMoList.Count == 0 ? null : QuaDaMoList;

    /// <summary>Những thứ đã góp cho hội đang tới, sáng sau hội thì hết. Null khi chưa góp gì.</summary>
    public IReadOnlyList<DaGopHoi>? GopHoi => GopHoiList.Count == 0 ? null : GopHoiList;

    /// <summary>Các lời nhờ đã dán, cả đã giúp lẫn chưa. Null khi làng chưa có lời nhờ nào.</summary>
    public IReadOnlyList<DaDanLoiNho>? LoiNho => LoiNhoList.Count == 0 ? null : LoiNhoList;

    /// <summary>Phố chợ: trả giá hôm nay, hàng lạ đã mua, chỗ đã tới. Null khi bản game không có phố.</summary>
    public TrangThaiPho? Pho { get; internal set; } = pho;

    /// <summary>Đã nghe mỗi mạch chuyện tới kỳ nào. Null khi chưa nghe kỳ nào.</summary>
    public IReadOnlyList<DaNgheChuyen>? ChuyenDaNghe => ChuyenDaNgheList.Count == 0 ? null : ChuyenDaNgheList;

    /// <summary>Kỳ chuyện đang kể dở, null khi không ai kể.</summary>
    public DangKe? DangKe { get; internal set; } = dangKe;

    /// <summary>Mỗi làng một sổ việc. Null khi bản game này không có sổ, hoặc bản lưu có từ trước khi có sổ.</summary>
    public IReadOnlyList<SoViec>? SoViec => SoViecList.Count == 0 ? null : SoViecList;

    /// <summary>Ô này nằm trên đất riêng của một người chơi máy đang có mặt.</summary>
    internal bool IsOnPlot(GameData data, TrangThaiVung region, Tile t) =>
        BanChoiList.Count > 0 && data.HasBed(data.BanDo[region.BanDo]) && data.BanChoi.Dat.Any(plot => plot.Khu.Contains(t));

    /// <summary>Bản sao không dùng chung phần nào đổi được với bản gốc.</summary>
    internal GameState Copy() => new(Ngay, BuocTrongNgay, IdKe, Xu, DoCuDaTraoList, CongCuList, NhanVat,
        NguoiChoi.Copy(), [.. VungList.Select(v => v.Copy())], GiuLaiList, ThanThietList, [.. BanChoiList.Select(b => b.Copy())], MaLang, QuaDaMoList, GopHoiList, LoiNhoList, ChuyenDaNgheList, DangKe, [.. SoViecList.Select(b => b.Copy())], Nha, LangSong?.Copy(), SoCaList, Pho?.Copy(), CanMonList, DaBanList);
}

/// <summary>Người chơi là ai, chọn từ các danh sách trong <c>dang_nguoi.json</c>. Chỉ để nhìn và để gọi tên, không đổi luật chơi.</summary>
public sealed record NhanVat(string Ten, string GuongMat, string KieuToc, string MauToc, string MauAo, bool DoiNon)
{
    public static NhanVat DefaultOf(GameData data) =>
        new(data.DangNguoi.Ten, data.DangNguoi.GuongMat[0], data.DangNguoi.KieuToc[0], data.DangNguoi.MauToc[0], data.DangNguoi.MauAo[0], DoiNon: false);

    /// <summary>Mọi lựa chọn đều có trong dữ liệu, tên có chữ, không quá dài và không có ký tự điều khiển.</summary>
    public bool FitsIn(DangNguoi options) =>
        !string.IsNullOrWhiteSpace(Ten) && Ten == Ten.Trim() && Ten.Length <= options.TenDaiNhat && !Ten.Any(char.IsControl)
        && options.GuongMat.Contains(GuongMat) && options.KieuToc.Contains(KieuToc) && options.MauToc.Contains(MauToc) && options.EveryShirt.Contains(MauAo);
}

/// <summary>Một gói quà từ bạn ở làng khác, đi trong một tệp riêng.</summary>
/// <param name="Ma">Mỗi gói một mã.</param>
/// <param name="Cho">Mã của làng nhận quà.</param>
public sealed record QuaTham(string Ma, string Cho, NhanVat NguoiGui, string Mon, int So)
{
    private const int LongestCode = 64;

    /// <summary>Gói quà lấy từ tệp có dùng được với dữ liệu của bản game này không.</summary>
    public bool FitsIn(GameData data) =>
        IsCode(Ma) && IsCode(Cho) && NguoiGui.FitsIn(data.DangNguoi) && data.Mon.ContainsKey(Mon) && So > 0 && So <= data.CanBang.SangTham.QuaNhieuNhat;

    public static bool IsCode(string code) => code.Length is > 0 and <= LongestCode && code.All(char.IsAsciiLetterOrDigit);
}

/// <summary>Kho của làng này lúc nào cũng để dành chừng này đơn vị, không đem bán.</summary>
public sealed record MucGiu(string LangId, string Mon, int So);

/// <param name="Gop">Id trong <c>gop</c> của ngày hội.</param>
public sealed record DaGopHoi(string LangId, string Gop);

/// <param name="Xong">Người chơi đã giúp. Giữ lại để chưa nhờ hết các chuyện khác thì không nhờ lại chuyện cũ.</param>
public sealed record DaDanLoiNho(string LangId, string Id, bool Xong);

/// <param name="Ky">Đã nghe tới kỳ này, đếm từ 1.</param>
/// <param name="Ngay">Ngày nghe kỳ ấy; mỗi tối chỉ kể một kỳ.</param>
public sealed record DaNgheChuyen(string LangId, string Mach, int Ky, int Ngay);

/// <param name="Buoc">Số bước đã qua từ đầu kỳ.</param>
public sealed record DangKe(string Mach, int Ky, int Buoc);

/// <summary>Sổ việc của một làng.</summary>
/// <param name="xong">Các việc đã xong, id trong <c>nhiem_vu.json</c>.</param>
/// <param name="dem">Đã tự tay làm mỗi thứ bao nhiêu lần từ đầu ván.</param>
/// <param name="homNay">Những việc gợi ý của ngày <paramref name="ngayGoiY"/>.</param>
/// <param name="ngayGoiY">0 là chưa gợi ý lần nào.</param>
/// <param name="hoiTham">Những người đã hỏi thăm trong ngày.</param>
/// <param name="gop">Đã góp gì cho việc chung nào.</param>
public sealed class SoViec(
    string langId, IReadOnlyList<string> xong, IReadOnlyList<DemViec> dem, IReadOnlyList<ViecHomNay> homNay, int ngayGoiY, IReadOnlyList<string> hoiTham, IReadOnlyList<DaGopViec> gop)
{
    internal readonly List<string> XongList = [.. xong];
    internal readonly List<DemViec> DemList = [.. dem];
    internal readonly List<ViecHomNay> HomNayList = [.. homNay];
    internal readonly List<string> HoiThamList = [.. hoiTham];
    internal readonly List<DaGopViec> GopList = [.. gop];

    public string LangId { get; } = langId;
    public IReadOnlyList<string> Xong => XongList;
    public IReadOnlyList<DemViec> Dem => DemList;
    public IReadOnlyList<ViecHomNay> HomNay => HomNayList;
    public int NgayGoiY { get; internal set; } = ngayGoiY;
    public IReadOnlyList<string> HoiTham => HoiThamList;
    public IReadOnlyList<DaGopViec> Gop => GopList;

    internal SoViec Copy() => new(LangId, XongList, DemList, HomNayList, NgayGoiY, HoiThamList, GopList);
}

/// <param name="Viec">Tên số đếm, xem <see cref="Dich.Counter"/>.</param>
public sealed record DemViec(string Viec, int So);

/// <param name="Goc">Số đếm lúc gợi ý; đếm thêm từ đó.</param>
public sealed record ViecHomNay(string Id, int Goc, bool Xong);

/// <param name="Mon">Món hàng, hoặc <see cref="RuleIds.Xu"/>.</param>
public sealed record DaGopViec(string Viec, string Mon, int So);

/// <summary>Buổi gặt chung gần nhất của một vùng.</summary>
/// <param name="NgayCom">Ngày ăn cơm mới. Null là người chơi chưa mời.</param>
public sealed record VuGat(int NgayGat, int? NgayCom);

/// <param name="NgayTang">Ngày tặng gần nhất; mỗi người mỗi ngày nhận một món.</param>
public sealed record ThanThiet(string Nguoi, int Diem, int NgayTang);

/// <summary>Mọi thứ nằm trên bản đồ của một vùng.</summary>
public sealed class TrangThaiVung(
    string langId,
    string vungId,
    string banDo,
    IReadOnlyList<TrangThaiCongTrinh> congTrinh,
    IReadOnlyList<TrangThaiDong> dong,
    IReadOnlyList<TrangThaiRuong> ruong,
    IReadOnlyList<TaiNguyenDaLay> daLay,
    IReadOnlyList<TienDoNen> nenHoang,
    IReadOnlyList<TrangThaiVatNuoi> vatNuoi,
    IReadOnlyList<TrangThaiDanLang> danLang,
    VuGat? vuGat = null,
    IReadOnlyList<SoHang>? thu = null,
    IReadOnlyList<TrangThaiThu>? conThu = null,
    IReadOnlyList<TrangThaiBay>? bay = null,
    IReadOnlyList<int>? bongMat = null,
    IReadOnlyList<TrangThaiAp>? ap = null)
{
    internal readonly List<TrangThaiAp> ApList = [.. ap ?? []];

    /// <summary>Các ổ trứng đang ấp. Null khi không có ổ nào.</summary>
    public IReadOnlyList<TrangThaiAp>? Ap => ApList.Count == 0 ? null : ApList;

    internal readonly List<int> BongMatList = [.. bongMat ?? []];
    internal readonly List<SoHang> ThuList = [.. thu ?? []];
    internal readonly List<TrangThaiThu> ConThuList = [.. conThu ?? []];
    internal readonly List<TrangThaiBay> BayList = [.. bay ?? []];


    internal readonly List<TrangThaiCongTrinh> CongTrinhList = [.. congTrinh];
    internal readonly List<TrangThaiDong> DongList = [.. dong];
    internal readonly List<TrangThaiRuong> RuongList = [.. ruong];
    internal readonly List<TaiNguyenDaLay> DaLayList = [.. daLay];
    internal readonly List<TienDoNen> NenHoangList = [.. nenHoang];
    internal readonly List<TrangThaiVatNuoi> VatNuoiList = [.. vatNuoi];
    internal readonly List<TrangThaiDanLang> DanLangList = [.. danLang];

    public string LangId { get; } = langId;
    public string VungId { get; } = vungId;
    public string BanDo { get; } = banDo;
    public IReadOnlyList<TrangThaiCongTrinh> CongTrinh => CongTrinhList;

    /// <summary>Công trình của làng, không tính nhà cửa riêng của người chơi máy.</summary>
    internal IEnumerable<TrangThaiCongTrinh> OfVillage => CongTrinhList.Where(c => c.Chu == null);

    /// <summary>Các đống hàng trên đất, <c>Id</c> tăng dần.</summary>
    public IReadOnlyList<TrangThaiDong> Dong => DongList;

    /// <summary>Các ô ruộng đang có cây.</summary>
    public IReadOnlyList<TrangThaiRuong> Ruong => RuongList;

    /// <summary>Các ô tài nguyên đã chặt, cắt, đào và chưa có lại.</summary>
    public IReadOnlyList<TaiNguyenDaLay> DaLay => DaLayList;

    /// <summary>Các nền hoang đã đụng tới, kể cả nền dọn xong rồi. Nền chưa ai động vào thì không có ở đây.</summary>
    public IReadOnlyList<TienDoNen> NenHoang => NenHoangList;
    public IReadOnlyList<TrangThaiVatNuoi> VatNuoi => VatNuoiList;

    /// <summary>Những người có nhà ở vùng này, theo thứ tự dọn về.</summary>
    public IReadOnlyList<TrangThaiDanLang> DanLang => DanLangList;

    /// <summary>Đàn của mỗi loài đã bị săn bớt. Loài không có ở đây thì còn đủ.</summary>
    public IReadOnlyList<SoHang> Thu => ThuList;

    /// <summary>Thú rừng đang ra, mỗi loài bắn được một con.</summary>
    public IReadOnlyList<TrangThaiThu> ConThu => ConThuList;

    public IReadOnlyList<TrangThaiBay> Bay => BayList;

    /// <summary>Null khi vùng này chưa gặt chung lần nào.</summary>
    public VuGat? VuGat { get; internal set; } = vuGat;

    /// <summary>Khóa các bóng cá đã câu mất hoặc làm sợ hôm nay.</summary>
    public IReadOnlyList<int>? BongMat => BongMatList.Count == 0 ? null : BongMatList;

    internal TrangThaiVung Copy() => new(LangId, VungId, BanDo,
        [.. CongTrinhList.Select(c => new TrangThaiCongTrinh(c.Id, c.Loai, c.O, c.DemDaQua, c.Ton, c.Me, c.Chu, c.Cong, c.Noi))],
        [.. DongList.Select(d => new TrangThaiDong(d.Id, d.O, d.Mon, d.So))],
        [.. RuongList.Select(r => new TrangThaiRuong(r.O, r.Cay, r.Lon, r.DaTuoi, r.DaBon, r.DaCham))],
        DaLayList,
        NenHoangList,
        [.. VatNuoiList.Select(a => new TrangThaiVatNuoi(a.Id, a.Loai, a.Chuong, a.DaAn, a.Ten, a.DaVuotVe, a.Tuoi, a.Cho, a.DaBan))],
        [.. DanLangList.Select(v => new TrangThaiDanLang(v.Loai, v.Nha, v.O, v.OToi, v.BuocDi, v.MoiVe, v.Viec, v.NgayVe, v.NoiChuyen))], VuGat, ThuList, ConThuList, BayList, BongMatList, ApList);
}

/// <param name="Ngay">Ngày đã lấy.</param>
public sealed record TaiNguyenDaLay(Tile O, int Ngay);

/// <summary>Cúi ăn; vừa ngẩng đầu, chưa nhìn rõ; đang nghe ngóng; chạy.</summary>
public enum DangThu { AN, NGE, NGO, CHAY }

/// <summary>Con thú đang ra của một loài.</summary>
/// <param name="ConLai">Số bước còn lại của dáng này.</param>
/// <param name="Lan">Lần ra thứ mấy trong ngày, để mỗi lần ở một chỗ.</param>
/// <param name="RaLai">Đã chạy khuất hay bị bắt: tới bước này trong ngày mới có con ra lại. Null là đang ở ngoài.</param>
public sealed record TrangThaiThu(string Loai, Tile O, DangThu Dang, int ConLai, int Lan, int? RaLai = null)
{
    /// <summary>Có nhìn thấy trên bản đồ hay không.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsOut => RaLai == null || Dang == DangThu.CHAY && ConLai > 0;
}

/// <summary>Cái bẫy đang đặt.</summary>
/// <param name="Thu">Loài đã sập bẫy, null khi bẫy còn trống.</param>
public sealed record TrangThaiBay(Tile O, string? Thu = null);

/// <summary>Đang giương cung nhắm một con thú.</summary>
/// <param name="Buoc">Số bước từ lúc giương.</param>
/// <param name="NgoCon">Con thú đã ngẩng đầu: còn chừng này bước thì nó chạy. Null là nó chưa hay gì.</param>
public sealed record TrangThaiNgam(string Loai, int Buoc, int? NgoCon = null);

/// <param name="O">Ô trên trái của nền, như trong bản đồ.</param>
/// <param name="Lop">Số lớp đã dọn xong; bằng số lớp của nền là đã dọn sạch.</param>
/// <param name="Nhat">Số nhát đã làm trên lớp kế tiếp.</param>
/// <param name="NgayXongLop">Ngày dọn xong lớp gần nhất, chỉ có nghĩa khi vừa xong một lớp; đang dở lớp mới thì là 0.</param>
public sealed record TienDoNen(Tile O, int Lop, int Nhat, int NgayXongLop);

public enum Huong { Len, Phai, Xuong, Trai }

/// <summary><c>X</c>, <c>Y</c> là tâm hộp va chạm ở chân, tính bằng ô.</summary>
public sealed class TrangThaiNguoiChoi(
    string langId, string vungId, double x, double y, Huong huong, SoHang? tay, ViecDangLam? dangLam, IReadOnlyList<SoHang> tui, string? dangChon, CauCa? cauCa, int soLanCau,
    int? bung = null, double? suc = null, BuaNgon? bua = null, int? ngayMoiAn = null, TrangThaiNgam? ngam = null, IReadOnlyList<SoHang>? tayNghe = null, IReadOnlyList<SoHang>? ren = null, IReadOnlyList<string>? daHoc = null)
{
    internal readonly List<SoHang> RenList = [.. ren ?? []];
    internal readonly List<string> DaHocList = [.. daHoc ?? []];

    internal readonly List<SoHang> TayNgheList = [.. tayNghe ?? []];

    internal readonly List<SoHang> TuiList = [.. tui];

    /// <summary>Làng và vùng đang đứng.</summary>
    public string LangId { get; internal set; } = langId;
    public string VungId { get; internal set; } = vungId;
    public double X { get; internal set; } = x;
    public double Y { get; internal set; } = y;
    public Huong Huong { get; internal set; } = huong;

    /// <summary>Hàng đang cầm, null khi tay trống.</summary>
    public SoHang? Tay { get; internal set; } = tay;

    /// <summary>Việc đang làm dở, null khi rảnh. Đang làm thì không đi được.</summary>
    public ViecDangLam? DangLam { get; internal set; } = dangLam;

    /// <summary>Đồ nhẹ trong túi, mỗi món một ô.</summary>
    public IReadOnlyList<SoHang> Tui => TuiList;

    /// <summary>Món trong túi được dùng trước khi gieo, null nếu chưa chọn món nào.</summary>
    public string? DangChon { get; internal set; } = dangChon;

    /// <summary>Cần câu đang thả, null khi không câu.</summary>
    public CauCa? CauCa { get; internal set; } = cauCa;

    /// <summary>Số lần đã thả câu hôm nay.</summary>
    public int SoLanCau { get; internal set; } = soLanCau;

    /// <summary>Còn no thêm chừng này phút trong game. Null với người chơi máy và khách: họ không biết đói.</summary>
    public int? Bung { get; internal set; } = bung;

    /// <summary>Sức để làm việc nặng, null cùng lúc với <see cref="Bung"/>.</summary>
    public double? Suc { get; internal set; } = suc;

    /// <summary>Bữa ngon đang cho lợi thế.</summary>
    public BuaNgon? Bua { get; internal set; } = bua;

    /// <summary>Ngày gần nhất được dân làng mời ăn.</summary>
    public int? NgayMoiAn { get; internal set; } = ngayMoiAn;

    /// <summary>Đang giương cung, null khi không.</summary>
    public TrangThaiNgam? Ngam { get; internal set; } = ngam;

    /// <summary>Đã làm việc của mỗi nghề bao nhiêu lần. Null khi chưa làm gì.</summary>
    public IReadOnlyList<SoHang>? TayNghe => TayNgheList.Count == 0 ? null : TayNgheList;

    /// <summary>Công cụ đã đem rèn lại, mỗi món mấy lần. Null khi chưa rèn gì.</summary>
    public IReadOnlyList<SoHang>? Ren => RenList.Count == 0 ? null : RenList;

    /// <summary>Món ăn đã học được cách nấu. Null khi chưa học món nào.</summary>
    public IReadOnlyList<string>? DaHoc => DaHocList.Count == 0 ? null : DaHocList;

    internal void Forge(string tool)
    {
        int index = RenList.FindIndex(s => s.Mon == tool);
        if (index < 0) RenList.Add(new SoHang(tool, 1));
        else RenList[index] = RenList[index] with { So = RenList[index].So + 1 };
    }

    /// <summary>Sai nếu đã biết từ trước.</summary>
    internal bool Learn(string dish)
    {
        if (DaHocList.Contains(dish)) return false;
        DaHocList.Add(dish);
        return true;
    }

    /// <summary>Đang giữ phím đi khẽ. Đọc lại từ phím ở mỗi bước nên không lưu.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool DiKhe { get; internal set; }

    internal TrangThaiNguoiChoi Copy() => new(LangId, VungId, X, Y, Huong, Tay, DangLam, TuiList, DangChon, CauCa, SoLanCau, Bung, Suc, Bua, NgayMoiAn, Ngam, TayNgheList, RenList, DaHocList) { DiKhe = DiKhe };
}

/// <summary>Một người chơi máy: có thân người, tay và túi như người chơi, cộng với điều đang định làm.</summary>
/// <param name="id">Id trong <c>ban_choi.json</c>.</param>
/// <param name="hat">Số để chọn ngẫu nhiên lần kế tiếp. Lưu lại để cùng bản lưu thì cùng kết quả.</param>
/// <param name="cho">Còn đứng yên chừng này bước.</param>
/// <param name="soViec">Số việc đã làm cho làng hôm nay.</param>
/// <param name="yDinh">Null khi chưa nghĩ ra việc kế tiếp.</param>
/// <param name="oToi">Ô đang bước tới, null khi đang đứng giữa một ô.</param>
/// <param name="nha">Id căn nhà mới nhất mình đã dựng, kể cả khi còn dở. Null khi chưa có.</param>
/// <param name="kho">Hàng chất ở mảnh đất riêng. Null với người ở lại giúp làng, và khi chưa có gì.</param>
/// <param name="xu">Tiền riêng.</param>
/// <param name="nho">Điều người chơi đang nhờ, một khóa của <c>nho</c> trong <c>ban_choi.json</c>.</param>
public sealed class TrangThaiBanChoi(string id, TrangThaiNguoiChoi than, uint hat, int cho, int soViec, YDinh? yDinh, Tile? oToi, int? nha = null, IReadOnlyDictionary<string, int>? kho = null, int? xu = null, string? nho = null,
    QuanHe? quanHe = null, int? giupDen = null, bool? dangGiup = null, SoHang? xin = null)
{
    internal readonly OrderedDictionary<string, int> KhoRieng = kho == null ? [] : new(kho);

    public string Id { get; } = id;
    public TrangThaiNguoiChoi Than { get; } = than;
    public uint Hat { get; internal set; } = hat;
    public int Cho { get; internal set; } = cho;
    public int SoViec { get; internal set; } = soViec;
    public YDinh? YDinh { get; internal set; } = yDinh;
    public Tile? OToi { get; internal set; } = oToi;
    public int? Nha { get; internal set; } = nha;
    public IReadOnlyDictionary<string, int>? Kho => KhoRieng.Count == 0 ? null : KhoRieng;
    public int? Xu { get; internal set; } = xu;
    public string? Nho { get; internal set; } = nho;

    /// <summary>Chuyện giữa người này và người chơi, null khi chưa có gì.</summary>
    public QuanHe? QuanHe { get; internal set; } = quanHe;

    /// <summary>Nhận giúp tới bước này trong ngày.</summary>
    public int? GiupDen { get; internal set; } = giupDen;

    /// <summary>Đã cất xong hàng của mình và đang làm cho làng. Trong lúc đó hàng trên tay là của làng.</summary>
    public bool? DangGiup { get; internal set; } = dangGiup;

    /// <summary>Món đang xin người chơi.</summary>
    public SoHang? Xin { get; internal set; } = xin;

    [JsonIgnore]
    public bool IsHelping => DangGiup == true;

    /// <summary>Đã tới nơi và đang làm một việc không qua phím E, như đóng đục hay cất vào đống hàng riêng, tới khi <see cref="Cho"/> hết.</summary>
    public bool DangLamThem => YDinh is { Buoc: > 0 } && Cho > 0;

    internal TrangThaiBanChoi Copy() => new(Id, Than.Copy(), Hat, Cho, SoViec, YDinh, OToi, Nha, Kho, Xu, Nho, QuanHe, GiupDen, DangGiup, Xin);
}

/// <summary>Độ quen và trí nhớ của một người chơi máy về người chơi. Ngày 0 là chưa bao giờ.</summary>
/// <param name="NoCong">Số lần họ giúp nhiều hơn số lần được giúp lại.</param>
public sealed record QuanHe(int Diem = 0, int NgayNoi = 0, int NgayTuoi = 0, int NgayTang = 0, int NgayGiup = 0, int NoCong = 0, IReadOnlyList<KyNiem>? KyNiem = null);

/// <param name="Loai">Một trong <see cref="Memory"/>.</param>
/// <param name="Mon">Món được tặng hay được giúp, hoặc việc đã sang giúp.</param>
/// <param name="DaNhac">Đã nhắc lại trong một câu chào.</param>
public sealed record KyNiem(string Loai, string? Mon, int Ngay, bool DaNhac);

/// <summary>Các loại chuyện được nhớ.</summary>
public static class Memory
{
    public const string Water = "tuoi", Gift = "tang", Given = "giup", Helped = "sang_giup";
    public static IReadOnlyList<string> All { get; } = [Water, Gift, Given, Helped];
}

/// <param name="Viec">Một việc của phím E, hoặc một trong <see cref="RuleIds.CompanionPastimes"/>.</param>
/// <param name="O">Ô đích, ở vùng <paramref name="VungId"/>.</param>
/// <param name="Buoc">Số bước đã qua từ lúc định, để biết khi nào là đi mãi không tới.</param>
public sealed record YDinh(string Viec, string VungId, Tile O, int Buoc);

/// <param name="O">Ô nước có phao.</param>
/// <param name="Mon">Con cá sẽ cắn, đã định từ lúc thả.</param>
/// <param name="Cho">Còn mấy bước nữa thì phao chìm. Từ 0 trở xuống là đang chìm.</param>
/// <param name="Co">Cỡ con đang cắn: 0 giật là lên, 1 phải kéo năm nhịp, 2 phải bắt nhịp sủi bọt.</param>
/// <param name="Bong">Khóa của bóng cá đang ăn mồi, null nếu quăng chỗ không có bóng.</param>
/// <param name="Keo">Đã giật trúng và đang kéo.</param>
/// <param name="Nhip">Số nhịp đã kéo được.</param>
/// <param name="Buoc">Cá vừa: số bước từ lần bấm gần nhất. Cá to: số bước của lượt vùng và sủi bọt hiện giờ.</param>
/// <param name="Vong">Cá to: lượt thứ mấy.</param>
/// <param name="Lo">Cá to: số lần sủi bọt liền đã lỡ.</param>
/// <param name="Do">Dây còn đỏ mấy bước.</param>
public sealed record CauCa(Tile O, string Mon, int Cho, int Co = 0, bool DauDan = false, int Dai = 0, int? Bong = null,
    bool Keo = false, int Nhip = 0, int Buoc = 0, int Vong = 0, int Lo = 0, int Do = 0)
{
    // Là hàm chứ không phải thuộc tính, để không thành một khóa của bản lưu.
    public bool IsBiting() => Cho <= 0;
}

public sealed record SoHang(string Mon, int So);

/// <summary>Một loài trong sổ cá.</summary>
/// <param name="So">Số con đã câu.</param>
/// <param name="DaiNhat">Con dài nhất, tính bằng xăng-ti-mét.</param>
/// <param name="DauDan">Đã từng câu được con đầu đàn.</param>
public sealed record DaCau(string Mon, int So, int DaiNhat, bool DauDan);

/// <param name="Mon">Id trong <c>mon_an.json</c>.</param>
/// <param name="Con">Lợi thế còn kéo dài chừng này phút trong game.</param>
public sealed record BuaNgon(string Mon, int Con);

/// <param name="BuocLam">Số bước đã làm.</param>
public sealed record ViecDangLam(string Viec, Tile O, int BuocLam);

public sealed class TrangThaiCongTrinh(int id, string loai, Tile o, int demDaQua, IReadOnlyDictionary<string, int>? ton = null, IReadOnlyDictionary<string, int>? me = null, string? chu = null, int? cong = null, bool? noi = null)
{
    /// <summary>Chuồng đã nới.</summary>
    public bool? Noi { get; internal set; } = noi;

    internal readonly OrderedDictionary<string, int>? TonKho = ton == null ? null : new(ton);

    public int Id { get; } = id;
    /// <summary>Chỉ đổi khi nhà mình lên bậc, hoặc xoay công trình lúc dời.</summary>
    public string Loai { get; internal set; } = loai;
    public Tile O { get; internal set; } = o;
    public int DemDaQua { get; internal set; } = demDaQua;

    /// <summary>Tồn kho theo món; món chưa cất lần nào thì không có khóa. Null nếu không phải kho.</summary>
    public IReadOnlyDictionary<string, int>? Ton => TonKho;

    /// <summary>Xưởng đang làm: hàng sáng mai sẽ ra. Null khi hôm nay chưa làm, hoặc không phải xưởng.</summary>
    public IReadOnlyDictionary<string, int>? Me { get; internal set; } = me;

    /// <summary>Id người chơi máy đã dựng cho riêng mình. Null là của làng.</summary>
    public string? Chu { get; } = chu;

    /// <summary>Số lần người chơi máy đã đóng đục cho nấc đang dựng. Null khi chưa ai giúp.</summary>
    public int? Cong { get; internal set; } = cong;
}

/// <summary>Đống hàng trên đất, mỗi đống một món.</summary>
public sealed class TrangThaiDong(int id, Tile o, string mon, int so)
{
    public int Id { get; } = id;
    public Tile O { get; internal set; } = o;
    public string Mon { get; } = mon;
    public int So { get; internal set; } = so;
}

/// <summary>Một cây trên ô ruộng.</summary>
public sealed class TrangThaiRuong(Tile o, string cay, int lon, bool daTuoi, bool daBon = false, IReadOnlyList<string>? daCham = null)
{
    public Tile O { get; } = o;
    public string Cay { get; } = cay;

    /// <summary>Số đêm đã được tưới, cộng những lần bón phân, dừng ở <c>so_dem_chin</c>.</summary>
    public int Lon { get; internal set; } = lon;
    public bool DaTuoi { get; internal set; } = daTuoi;

    /// <summary>Hôm nay đã được bón phân.</summary>
    public bool DaBon { get; internal set; } = daBon;

    /// <summary>Những việc chăm thêm đã làm cho vụ này. Null khi chưa làm việc nào.</summary>
    public IReadOnlyList<string>? DaCham { get; internal set; } = daCham;

    // Là hàm chứ không phải thuộc tính, để không thành một khóa của bản lưu.
    public bool HasHad(string care) => DaCham?.Contains(care) == true;
}

/// <summary>Một con vật; <c>Chuong</c> là id của công trình nó ở.</summary>
public sealed class TrangThaiVatNuoi(int id, string loai, int chuong, bool daAn, string? ten = null, bool daVuotVe = false, int? tuoi = null, int? cho = null, bool? daBan = null)
{
    /// <summary>Số ngày được ăn. Null là con có sẵn hoặc mua ở thuyền, tính theo <c>tuoi_giong</c> của loài.</summary>
    public int? Tuoi { get; internal set; } = tuoi;

    /// <summary>Đã được ăn chừng này ngày để đẻ lứa kế.</summary>
    public int? Cho { get; internal set; } = cho;

    /// <summary>Đã bán, sáng mai lái buôn tới dắt đi.</summary>
    public bool? DaBan { get; internal set; } = daBan;

    public int Id { get; } = id;
    public string Loai { get; } = loai;
    public int Chuong { get; } = chuong;
    public bool DaAn { get; internal set; } = daAn;

    /// <summary>Null khi chưa ai đặt tên.</summary>
    public string? Ten { get; internal set; } = ten;

    /// <summary>Hôm nay đã được vuốt ve.</summary>
    public bool DaVuotVe { get; internal set; } = daVuotVe;
}

/// <summary>Một người dân đã về làng. Đi từng ô một, từ tâm ô <c>O</c> sang tâm ô <c>OToi</c>; đứng yên thì hai ô là một.</summary>
/// <param name="nha">Id của căn nhà người này ở.</param>
/// <param name="buocDi">Số bước đã đi từ <c>O</c> sang <c>OToi</c>.</param>
/// <param name="moiVe">Vừa dọn về, chưa tới nhà hoặc còn đứng ở cửa với người ra đón.</param>
/// <param name="viec">Việc chở hàng đang làm, null khi không có.</param>
/// <param name="ngayVe">Ngày dọn về làng; người ở sẵn thì là ngày đầu tiên.</param>
/// <param name="noiChuyen">Còn đứng nói chuyện chừng này bước nữa, null khi không nói với ai.</param>
public sealed class TrangThaiDanLang(string loai, int nha, Tile o, Tile oToi, int buocDi, bool moiVe, ViecCho? viec, int ngayVe, int? noiChuyen = null)
{
    public string Loai { get; } = loai;
    public int Nha { get; } = nha;
    public Tile O { get; internal set; } = o;
    public Tile OToi { get; internal set; } = oToi;
    public int BuocDi { get; internal set; } = buocDi;
    public bool MoiVe { get; internal set; } = moiVe;
    public ViecCho? Viec { get; internal set; } = viec;
    public int NgayVe { get; } = ngayVe;
    public int? NoiChuyen { get; internal set; } = noiChuyen;
}

/// <summary>Một chuyến chở hàng về kho hoặc ra sân phơi, có thể ghé vài đống cùng món cho đầy gánh.</summary>
/// <param name="Dong">Id của đống hàng đang tới, chỉ có nghĩa khi đang đi lấy.</param>
/// <param name="So">Lượng đang giữ ở đống đó khi đi lấy, hoặc cả gánh trên vai khi gánh về.</param>
/// <param name="Kho">Id của kho hoặc sân phơi nhận hàng.</param>
/// <param name="DaGom">Khi đi lấy: lượng đã có trên vai từ các đống trước.</param>
/// <param name="GheThem">Các đống ghé sau, theo thứ tự. Null là không ghé đâu nữa.</param>
public sealed record ViecCho(int Dong, string Mon, int So, int Kho, TrangThaiViec TrangThai, int DaGom = 0, IReadOnlyList<ChangGhe>? GheThem = null)
{
    /// <summary>Hàng đang ở trên vai.</summary>
    public int OnShoulder() => TrangThai == TrangThaiViec.DangGanh ? So : DaGom;

    /// <summary>Mọi đống còn phải tới lấy, đống sắp tới đứng đầu.</summary>
    public IReadOnlyList<ChangGhe> Stops() => TrangThai == TrangThaiViec.DangGanh ? [] : [new ChangGhe(Dong, So), .. GheThem ?? []];

    /// <summary>Lượng còn nằm trong các đống mà chuyến này đã giữ.</summary>
    public int ToPickUp() => Stops().Sum(s => s.So);

    /// <summary>Vẫn chuyến này nhưng chỉ còn ghé những đống sau. Hết đống thì gánh về, vai trống thì bỏ việc.</summary>
    internal ViecCho? With(int onShoulder, IReadOnlyList<ChangGhe> stops) =>
        stops.Count > 0 ? this with { Dong = stops[0].Dong, So = stops[0].So, DaGom = onShoulder, GheThem = stops.Count > 1 ? [.. stops.Skip(1)] : null }
        : onShoulder > 0 ? this with { So = onShoulder, TrangThai = TrangThaiViec.DangGanh, DaGom = 0, GheThem = null }
        : null;
}

/// <param name="Dong">Id của đống hàng.</param>
/// <param name="So">Lượng đã giữ ở đống đó.</param>
public sealed record ChangGhe(int Dong, int So);

public enum TrangThaiViec { DiLay, DangGanh }

/// <param name="Gian">Các gian đã dựng xong, theo thứ tự dựng.</param>
/// <param name="DangDung">Bậc nhà hoặc gian đang dựng, null khi không dựng gì.</param>
public sealed record TrangThaiNha(IReadOnlyList<string> Gian, string? DangDung = null, int DemDaQua = 0);

/// <summary>Phần trạng thái của "làng tự sống".</summary>
public sealed class TrangThaiLangSong(
    IReadOnlyList<HangGio> gio, IReadOnlyList<string> daSang, IReadOnlyList<string> coDu, IReadOnlyList<SoHang> the,
    IReadOnlyList<string> daGiup, IReadOnlyList<string> hen, IReadOnlyList<TrangThaiTro> tro, int soChuyen, BuoiDangGiup? buoi = null, ChuyenHomNay? chuyen = null)
{
    internal readonly List<HangGio> GioList = [.. gio];
    internal readonly List<string> DaSangList = [.. daSang], CoDuList = [.. coDu], DaGiupList = [.. daGiup], HenList = [.. hen];
    internal readonly List<SoHang> TheList = [.. the];
    internal readonly List<TrangThaiTro> TroList = [.. tro];

    /// <summary>Hàng đang có trong giỏ trước cửa từng người.</summary>
    public IReadOnlyList<HangGio> Gio => GioList;

    /// <summary>Hôm nay đã sang lấy món mình cần.</summary>
    public IReadOnlyList<string> DaSang => DaSangList;

    /// <summary>Đã có món mình cần, sáng mai giỏ được thêm.</summary>
    public IReadOnlyList<string> CoDu => CoDuList;

    /// <summary>Thẻ công đang treo ở hiên, <c>Mon</c> là id người cho thẻ.</summary>
    public IReadOnlyList<SoHang> The => TheList;

    /// <summary>Hôm nay đã giúp một buổi rồi.</summary>
    public IReadOnlyList<string> DaGiup => DaGiupList;

    /// <summary>Thẻ đã đưa lại, người ấy sẽ sang giúp vào đêm hoặc sáng tới.</summary>
    public IReadOnlyList<string> Hen => HenList;

    /// <summary>Những người còn ở lều ngoài đầm.</summary>
    public IReadOnlyList<TrangThaiTro> Tro => TroList;

    /// <summary>Số chuyện trong ngày đã xảy ra.</summary>
    public int SoChuyen { get; internal set; } = soChuyen;

    public BuoiDangGiup? Buoi { get; internal set; } = buoi;

    public ChuyenHomNay? Chuyen { get; internal set; } = chuyen;

    internal TrangThaiLangSong Copy() => new(GioList, DaSangList, CoDuList, TheList, DaGiupList, HenList,
        [.. TroList.Select(t => new TrangThaiTro(t.Loai, t.O, t.OToi, t.BuocDi))], SoChuyen, Buoi, Chuyen);
}

/// <summary>Một món trong giỏ của một người.</summary>
public sealed record HangGio(string Nguoi, string Mon, int So);

public sealed record BuoiDangGiup(string Nguoi, int Xong);

public sealed record ChuyenHomNay(string Id, bool CoMat, bool DaKe);

/// <summary>Người còn ở lều: đi từng ô một như dân làng.</summary>
public sealed class TrangThaiTro(string loai, Tile o, Tile oToi, int buocDi)
{
    public string Loai { get; } = loai;
    public Tile O { get; internal set; } = o;
    public Tile OToi { get; internal set; } = oToi;
    public int BuocDi { get; internal set; } = buocDi;
}

/// <summary>Cần <paramref name="Can"/> đã mòn mất <paramref name="Mon"/> điểm độ bền.</summary>
public sealed record CanMon(string Can, int Mon);

/// <param name="Noi">Chỗ mua: thuyền, phố chợ hay chợ làng.</param>
/// <param name="Mon">Khóa hạn: một món, hoặc nhóm món chung hạn.</param>
/// <param name="Ngay">Phiên nào: mỗi chỗ mỗi ngày là một phiên.</param>
public sealed record DaBan(string Noi, string Mon, int So, int Ngay);

/// <param name="Dem">Còn chừng này đêm nữa thì nở.</param>
/// <param name="So">Còn chừng này con chưa nở.</param>
public sealed record TrangThaiAp(int Chuong, string Loai, int Dem, int So);

/// <summary>Một món đang trả giá dở hôm nay.</summary>
/// <param name="Mon">Id dòng hàng.</param>
/// <param name="Gia">Giá đang nói.</param>
/// <param name="Lan">Đã xin bớt mấy lần.</param>
/// <param name="Doi">Người bán đang dỗi, không bớt nữa.</param>
/// <param name="Goi">Đã làm bộ bỏ đi một lần.</param>
public sealed record TraGia(string Mon, int Gia, int Lan, bool Doi, bool Goi);

/// <summary>Phần trạng thái của phố chợ.</summary>
/// <param name="ngay">Ngày mà các thứ tính theo ngày đang nói tới.</param>
public sealed class TrangThaiPho(
    int ngay, IReadOnlyList<TraGia>? traGia = null, IReadOnlyList<SoHang>? daMua = null, IReadOnlyList<SoHang>? daDua = null, IReadOnlyList<string>? daChao = null,
    IReadOnlyList<string>? hangDaMua = null, IReadOnlyList<string>? hangCho = null, IReadOnlyList<string>? daToi = null, int tin = 0, int soBat = 0, int ngayDon = 0)
{
    internal readonly List<TraGia> TraGiaList = [.. traGia ?? []];
    internal readonly List<SoHang> DaMuaList = [.. daMua ?? []], DaDuaList = [.. daDua ?? []];
    internal readonly List<string> DaChaoList = [.. daChao ?? []], HangDaMuaList = [.. hangDaMua ?? []], HangChoList = [.. hangCho ?? []], DaToiList = [.. daToi ?? []];

    public int Ngay { get; internal set; } = ngay;
    public IReadOnlyList<TraGia> TraGia => TraGiaList;

    /// <summary>Đã mua ở sạp không người hôm nay.</summary>
    public IReadOnlyList<SoHang> DaMua => DaMuaList;

    /// <summary>Đã bán cho người ở phố hôm nay.</summary>
    public IReadOnlyList<SoHang> DaDua => DaDuaList;

    public IReadOnlyList<string> DaChao => DaChaoList;

    /// <summary>Đồ lạ đã từng mua, mỗi thứ một lần trong đời.</summary>
    public IReadOnlyList<string> HangDaMua => HangDaMuaList;

    /// <summary>Đã mua mà chưa đem về tới nhà.</summary>
    public IReadOnlyList<string> HangCho => HangChoList;

    /// <summary>Những vùng đã đặt chân tới, để tô trên bản đồ giấy.</summary>
    public IReadOnlyList<string> DaToi => DaToiList;

    /// <summary>Ngày nghe tin gần nhất trong hôm nay, 0 là chưa nghe.</summary>
    public int Tin { get; internal set; } = tin;

    /// <summary>Số bát đã ăn ở quán.</summary>
    public int SoBat { get; internal set; } = soBat;

    /// <summary>Ngày gần nhất nghe đồn về phiên chợ.</summary>
    public int NgayDon { get; internal set; } = ngayDon;

    internal TrangThaiPho Copy() => new(Ngay, TraGiaList, DaMuaList, DaDuaList, DaChaoList, HangDaMuaList, HangChoList, DaToiList, Tin, SoBat, NgayDon);
}
