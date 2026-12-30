namespace VeLang.Data;

/// <summary>Phố chợ: ai đứng ở đâu, bán gì, mặc cả ra sao, mục 7 của MILESTONE_6_PLAN.md. Đọc từ <c>data/pho_cho.json</c>.</summary>
/// <param name="Vung">Vùng của phố.</param>
/// <param name="NgayPhien">Ngày phiên trong mỗi mùa.</param>
/// <param name="Tu">Giờ mở chợ.</param>
/// <param name="Den">Giờ tan chợ.</param>
public sealed record PhoCho(
    string Vung, IReadOnlyList<int> NgayPhien, ClockTime Tu, ClockTime Den, IReadOnlyList<NguoiPho> Nguoi,
    HatPho Hat, HangLa HangLa, HangHiem HangHiem, RenCongCu Ren, MayAo May, QuanAn An, TinDon Tin, SapVang Sap,
    IReadOnlyDictionary<string, HangSap>? Giong = null);

/// <param name="O">Ô người này đứng.</param>
/// <param name="Ban">Bán những loại gì: <c>hat</c>, <c>hang_la</c>, <c>ren</c>, <c>may</c>, <c>an</c>, <c>tin</c>, <c>cung</c>.</param>
/// <param name="LaiBuon">Ngày phiên mua mọi hàng và vật nuôi của làng.</param>
/// <param name="KienNhan">Bớt được chừng này lần thì dỗi.</param>
/// <param name="BotToiDa">Giá sàn thấp hơn giá niêm yết nhiều nhất chừng này phần.</param>
/// <param name="GiamThan">Mỗi mức thân, tới hai mức, giá niêm yết rẻ đi chừng này phần.</param>
/// <param name="Can">Món người này đang cần mỗi ngày, số lượng.</param>
/// <param name="Tra">Giá trả cho một đơn vị món đang cần.</param>
/// <param name="Dang">Đứng làm động tác này, hình là <c>dang.&lt;tên&gt;.png</c>.</param>
public sealed record NguoiPho(
    string Id, Tile O, ClockTime Tu, ClockTime Den, IReadOnlyList<string> Ban, IReadOnlyList<string> Thich, IReadOnlyList<string> Loi,
    int KienNhan = 3, double BotToiDa = 0.2, double GiamThan = 0,
    IReadOnlyDictionary<string, int>? Can = null, IReadOnlyDictionary<string, int>? Tra = null, string? Dang = null, bool LaiBuon = false);

/// <param name="Gap">Hạt ở phố đắt gấp chừng này lần giá thuyền.</param>
public sealed record HatPho(double Gap);

/// <param name="MoiPhien">Mỗi phiên bày chừng này món.</param>
public sealed record HangLa(int MoiPhien, IReadOnlyList<MonLa> Mon);

/// <param name="Id">Cũng là id của đồ trong <c>cong_trinh</c>.</param>
public sealed record MonLa(string Id, int Gia);

/// <param name="Gap">Trả gấp chừng này lần giá thuyền.</param>
/// <param name="Mon">Theo mùa: những món phố có thể đang hiếm.</param>
public sealed record HangHiem(int SoMon, double Gap, int NhieuNhat, IReadOnlyDictionary<string, IReadOnlyList<string>> Mon);

/// <param name="Gia">Giá lần rèn thứ nhất, thứ hai.</param>
/// <param name="Giam">Mỗi lần rèn, việc của công cụ ấy nhanh và đỡ sức thêm chừng này phần.</param>
public sealed record RenCongCu(IReadOnlyList<string> CongCu, IReadOnlyList<int> Gia, double Giam);

public sealed record MayAo(string AoBong, int GiaAoBong, int GiaNhuom);

/// <param name="Mon">Món ăn tại quán, id trong <c>mon_an</c>.</param>
/// <param name="HocSau">Ăn chừng này bát thì học được cách nấu.</param>
public sealed record QuanAn(string Mon, int Gia, int HocSau);

/// <param name="Don">Số câu đồn về điều lạ, khóa <c>tin_don.pho.N</c> từ 1.</param>
public sealed record TinDon(int Gia, int Don);

/// <summary>Cái sạp không người bán dưới cây gạo, chỉ có hàng ngày phiên.</summary>
public sealed record SapVang(Tile O, IReadOnlyDictionary<string, HangSap> Mon);

public sealed record HangSap(int So, int Gia);
