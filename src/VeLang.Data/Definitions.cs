namespace VeLang.Data;

// Tên thuộc tính trùng khóa JSON đổi sang PascalCase (so_dem thành SoDem), xem mục 2.3 của MILESTONE_1_PLAN.md.

/// <summary>Định nghĩa có id, để tra theo id.</summary>
public interface IDefinition
{
    string Id { get; }
}

/// <param name="CanCongCu">Việc nào cần công cụ gì. Việc trên tài nguyên thì ghi ở chính tài nguyên đó; không ghi là làm tay không.</param>
/// <param name="NangKho">Các bậc nâng kho, bậc đầu là kho mới dựng nên không ghi ở đây.</param>
/// <param name="PhanBon">Món trong túi đem bón cho cây.</param>
/// <param name="LoiNho">Lời nhờ dán ở quán. Null thì làng không có bảng lời nhờ.</param>
/// <param name="GioKhoiBep">Nhà có dân ở lên khói bếp trong khoảng giờ này.</param>
/// <param name="DoiCong">Cả làng gặt chung. Null thì ai làm ruộng người nấy.</param>
/// <param name="KeChuyen">Dân kể chuyện nối kỳ lúc tụ họp. Null thì chỉ nói bâng quơ.</param>
/// <param name="TamTrang">Lúc nào trên đầu dân làng hiện hình nhỏ gì; điều đúng đầu tiên được chọn.</param>
/// <param name="SoViec">Sổ việc: việc đầu tiên, việc của làng, việc hôm nay và việc chung. Null thì không có sổ.</param>
/// <param name="SinhTon">Đói, sức và bữa ăn. Null thì người chơi không biết đói, không biết mệt.</param>
public sealed record CanBang(
    int BuocMoiGiay,
    int BuocMoiPhutGame,
    ClockTime GioDay,
    ClockTime GioDung,
    ClockTime GioLenDen,
    ClockRange GioKhoiBep,
    ChiSoNguoiChoi NguoiChoi,
    ChiSoDanLang DanLang,
    int BanKinhGopDong,
    IReadOnlyList<int> BacDong,
    IReadOnlyDictionary<string, double> GiayLam,
    IReadOnlyDictionary<string, string> CanCongCu,
    ChiSoCauCa CauCa,
    ChiSoTui Tui,
    IReadOnlyDictionary<string, int> BanDau,
    IReadOnlyDictionary<string, int> GiuLai,
    ChiSoThanThiet ThanThiet,
    ChiSoSangTham SangTham,
    IReadOnlyList<string> DungDuoc,
    IReadOnlyList<BacKho>? NangKho = null,
    string? PhanBon = null,
    ChiSoLoiNho? LoiNho = null,
    ChiSoDoiCong? DoiCong = null,
    ChiSoKeChuyen? KeChuyen = null,
    IReadOnlyList<TamTrang>? TamTrang = null,
    ChiSoSoViec? SoViec = null,
    ChiSoSinhTon? SinhTon = null,
    NhaMinh? NhaMinh = null,
    ChiSoSan? San = null,
    ChiSoLangSong? LangSong = null)
{
    /// <summary>Số bước từ <c>gio_day</c> tới <c>gio_dung</c>.</summary>
    public int BuocMoiNgay => (GioDung.Minutes - GioDay.Minutes) * BuocMoiPhutGame;

    /// <summary>Giờ trong game khi đã qua chừng đó bước kể từ <c>gio_day</c>.</summary>
    public ClockTime TimeAt(int step) => new(GioDay.Minutes + step / BuocMoiPhutGame);

    /// <summary>Số bước để làm xong một việc có trong <c>giay_lam</c>.</summary>
    public int StepsFor(string action) =>
        Math.Max(1, (int)Math.Round(GiayLam[action] * BuocMoiGiay, MidpointRounding.AwayFromZero));

    /// <summary>Số bước dân làng đi hết một ô.</summary>
    /// <param name="speed">Ô đó đi nhanh gấp mấy lần, xem <see cref="CongTrinh.DiNhanh"/>.</param>
    public int StepsPerTile(double speed = 1) => Math.Max(1, (int)Math.Round(BuocMoiGiay / (DanLang.TocDo * speed), MidpointRounding.AwayFromZero));

    /// <summary>Số bước người ra đón và người mới về đứng nói chuyện với nhau.</summary>
    public int GreetingSteps => (int)Math.Round(DanLang.GiayDonNguoi * BuocMoiGiay, MidpointRounding.AwayFromZero);

    /// <summary>Cứ chừng này bước thì người làm ruộng xong một ô.</summary>
    public int FieldWorkSteps => Math.Max(1, (int)Math.Round(DanLang.GiayLamRuong * BuocMoiGiay, MidpointRounding.AwayFromZero));

    /// <summary>Đống hàng cao mấy bậc: số ngưỡng trong <c>bac_dong</c> mà lượng hàng đã đạt.</summary>
    public int StackHeight(int amount) => BacDong.Count(threshold => amount >= threshold);
}

/// <summary>Mọi kho của làng cùng lên bậc này khi làng có đủ các thứ trong <c>can</c>, và đã qua các bậc trước.</summary>
/// <param name="Id">Cách chở hàng của bậc này, ví dụ <c>xe_day</c>.</param>
/// <param name="Can">Số công trình đã xong, hoặc số con vật, của từng loại.</param>
/// <param name="HeSo">Kho chứa gấp mấy lần lúc mới dựng.</param>
/// <param name="Tam">Dân ra tới đâu để gánh hàng về.</param>
/// <param name="SucGanh">Dân làng chở được chừng này mỗi chuyến.</param>
public sealed record BacKho(string Id, IReadOnlyDictionary<string, int> Can, double HeSo, double Tam, int SucGanh) : IDefinition;

/// <param name="GioDen">Khách tới làng bạn lúc mấy giờ, dù bên ấy lưu lúc nào, để tới nơi là thấy cả làng đang làm việc.</param>
/// <param name="QuaNhieuNhat">Một gói quà nhiều nhất chừng này đơn vị.</param>
public sealed record ChiSoSangTham(ClockTime GioDen, int QuaNhieuNhat);

public sealed record ChiSoNguoiChoi(double TocDo, int SucGanh, Box HopChan);

/// <param name="GiayCho">Thả câu rồi chờ từ mấy tới mấy giây thì phao chìm.</param>
/// <param name="GiayCan">Phao chìm trong chừng này giây, bấm lúc đó mới được cá.</param>
public sealed record ChiSoCauCa(IReadOnlyList<double> GiayCho, double GiayCan, ChiSoBongCa? Bong = null, ChiSoKeoCa? Keo = null);

/// <summary>Bóng cá dưới nước, xem <c>docs/CAU_CA.md</c>.</summary>
/// <param name="OMoiBong">Cứ chừng này ô nước quăng tới được thì có một bóng.</param>
/// <param name="GioOLai">Một bóng ở lại chừng này giờ trong game.</param>
/// <param name="GiayCan">Quăng cạnh bóng thì chờ từ mấy tới mấy giây cá cắn.</param>
/// <param name="TamNgang">Quăng được lệch sang hai bên chừng này ô.</param>
public sealed record ChiSoBongCa(int OMoiBong, int ItNhat, int GioOLai, IReadOnlyList<double> GiayCan, int TamNgang);

/// <summary>Kéo cá vừa và cá to.</summary>
/// <param name="NhipVua">Cá vừa cần bấm chừng này nhịp.</param>
/// <param name="GiayGianh">Ngừng tay chừng này giây thì cá vừa giành lại một nhịp.</param>
/// <param name="NhipTo">Cá to cần bắt đúng chừng này lần sủi bọt.</param>
/// <param name="GiayVung">Cá to vùng từ mấy tới mấy giây rồi mới sủi bọt.</param>
/// <param name="GiayDo">Bấm lúc cá vùng thì dây đỏ chừng này giây.</param>
/// <param name="LoBot">Lỡ chừng này lần sủi bọt liền thì sổng.</param>
public sealed record ChiSoKeoCa(int NhipVua, double GiayGianh, int NhipTo, IReadOnlyList<double> GiayVung, double GiayBot, double GiayDo, int LoBot);

/// <param name="DiemThich">Điểm khi tặng đúng món người đó thích.</param>
/// <param name="DiemKhac">Điểm của mọi món khác. Không món nào bị trừ.</param>
/// <param name="Muc">Tổng điểm để lên từng mức, tăng dần.</param>
/// <param name="TamThichGan">Nhà cách thứ mình thích nhiều nhất chừng này ô thì coi là ở gần, đo từ cửa tới cửa.</param>
/// <param name="Moc">Thân tới mức nào thì có thay đổi gì. Null thì chỉ mở chuyện.</param>
public sealed record ChiSoThanThiet(int DiemThich, int DiemKhac, IReadOnlyList<int> Muc, int TamThichGan, MocThan? Moc = null)
{
    public int LevelAt(int points) => Muc.Count(needed => points >= needed);
}

/// <param name="NhieuNhat">Số mảnh giấy đúng mùa dán cùng lúc.</param>
/// <param name="CachNgay">Cứ chừng này ngày thì thêm một mảnh, nếu còn chỗ.</param>
/// <param name="Diem">Giúp xong một lời nhờ thì thân thêm chừng này điểm.</param>
public sealed record ChiSoLoiNho(int NhieuNhat, int CachNgay, int Diem);

/// <param name="MoiNgay">Mỗi sáng gợi ý chừng này việc hôm nay.</param>
/// <param name="TuNgay">Từ ngày này mới có việc hôm nay, và phải xong các việc đầu tiên đã.</param>
/// <param name="Diem">Làm xong một việc hôm nay thì thân thêm chừng này điểm với người gợi ý.</param>
/// <param name="LoXu">Mỗi lần bấm góp xu cho việc chung thì góp nhiều nhất chừng này.</param>
/// <param name="ChuaCho">Món đồ của việc chung không đặt sát chỗ cả làng ngồi: chừa mỗi bên chừng này cột, và nửa số đó hàng.</param>
/// <param name="LoiDon">Sổ ghi cùng lúc nhiều nhất chừng này lời đồn.</param>
public sealed record ChiSoSoViec(int MoiNgay, int TuNgay, int Diem, int LoXu, int ChuaCho, int LoiDon);

/// <summary>
/// Đổi công: sáng nào có đủ lúa chín thì cả làng bỏ việc riêng ra gặt chung. Gặt xong người chơi mời cả làng một bữa cơm mới, hôm nào
/// mời cũng được, không mời cũng không sao.
/// </summary>
/// <param name="ItNhat">Sáng ra có ít nhất chừng này ô chín, của các cây có <c>doi_cong</c>.</param>
/// <param name="ItNguoi">Vùng có ruộng phải có ít nhất chừng này người ở.</param>
/// <param name="Tu">Trước giờ này mọi người ra đứng ở ruộng, tới giờ thì cùng gặt.</param>
/// <param name="Den">Từ giờ này ai về việc nấy, còn lại bao nhiêu thì mai gặt tiếp.</param>
/// <param name="GiayGat">Mỗi người gặt một ô mất chừng này giây thật. Chậm hơn người chơi, để người chơi còn được gặt cùng.</param>
/// <param name="Com">Nấu bữa cơm mới bằng một trong các cách này, lấy từ kho của làng.</param>
/// <param name="Tiec">Id của bữa cơm trong <c>ngay_hoi.json</c>.</param>
/// <param name="MoiTruoc">Mời trước giờ này thì tối nay ăn, muộn hơn thì để tối mai.</param>
/// <param name="Diem">Ai tới ăn cũng thân thêm chừng này điểm.</param>
public sealed record ChiSoDoiCong(
    int ItNhat, int ItNguoi, ClockTime Tu, ClockTime Den, double GiayGat, IReadOnlyList<IReadOnlyDictionary<string, int>> Com, string Tiec, ClockTime MoiTruoc, int Diem);

/// <param name="GiayMoiCau">Mỗi câu hiện chừng này giây thật.</param>
/// <param name="Tam">Người chơi đứng cách chỗ tụ họp trong chừng này ô thì chuyện mới bắt đầu, đi xa hơn thì người ta dừng lời, để lần sau kể lại kỳ ấy.</param>
/// <param name="MoCungLuc">Nhiều nhất chừng này mạch chuyện đang dở; kể xong một mạch mới mở mạch khác.</param>
public sealed record ChiSoKeChuyen(double GiayMoiCau, double Tam, int MoCungLuc);

/// <summary>Hình nhỏ trên đầu, để nhìn là hiểu vì sao họ sắp làm việc đó. Không có thanh số nào đằng sau, không ai buồn vì người chơi.</summary>
/// <param name="Lam">Đang trong một trong các buổi này của lịch.</param>
/// <param name="ViecThich">Đang làm đúng việc vặt mình thích.</param>
/// <param name="Tu">Chỉ trong khoảng giờ này.</param>
/// <param name="Nang">Chỉ ngày không mưa.</param>
public sealed record TamTrang(string Id, IReadOnlyList<string>? Lam = null, bool ViecThich = false, ClockRange? Tu = null, bool Nang = false) : IDefinition;

/// <summary>Từ mức nào thì có thay đổi thấy được nào.</summary>
/// <param name="TrongHoa">Người đó trồng hoa trước cửa nhà mình.</param>
/// <param name="BieuQua">Lâu lâu sáng ra có quà của người đó trước cửa nhà người chơi, món ghi ở <c>bieu</c>.</param>
/// <param name="SangChoi">Lâu lâu buổi tối người đó sang ngồi trước cửa nhà người chơi.</param>
/// <param name="KyVat">Người đó tặng một kỷ vật, bày trên kệ cạnh nhà người chơi.</param>
/// <param name="CachNgay">Biếu quà và sang chơi cách nhau chừng này ngày, mỗi người lệch nhau một ngày. Không để chia hết số ngày một mùa, kẻo có người lần nào cũng gặp đúng ngày mưa.</param>
public sealed record MocThan(int TrongHoa, int BieuQua, int SangChoi, int KyVat, int CachNgay);

/// <param name="SoLoai">Số món khác nhau đựng được.</param>
/// <param name="MoiLoai">Số đơn vị tối đa của mỗi món.</param>
public sealed record ChiSoTui(int SoLoai, int MoiLoai);

/// <param name="GiayViecVat">Làm một việc vặt chừng này giây rồi sang việc khác.</param>
/// <param name="TamViecVat">Việc vặt làm cách cửa kho, cửa chuồng nhiều nhất chừng này ô.</param>
/// <param name="TamGheThem">Gánh chưa đầy thì ghé thêm đống cùng món cách nhiều nhất chừng này ô đường đi.</param>
/// <param name="GiayDonNguoi">Người ra đón và người mới về nói chuyện ở cửa mấy giây thật, mỗi người một câu.</param>
/// <param name="GiayLamRuong">Người làm ruộng tưới hoặc gặt một ô mất chừng này giây thật, tính cả bước sang ô bên.</param>
public sealed record ChiSoDanLang(double TocDo, int SucGanh, int BuocTimViec, double GiayViecVat, int TamViecVat, int TamGheThem, double GiayDonNguoi, double GiayLamRuong);

/// <summary>
/// Đói, sức và bữa ăn, mục 2 của MILESTONE_6_PLAN.md. Bụng đếm bằng số phút trong game còn no, sức từ 0 tới <c>suc_day</c>.
/// </summary>
/// <param name="BungDay">No nhất thì được chừng này phút.</param>
/// <param name="BungDau">Ván mới bắt đầu với chừng này.</param>
/// <param name="Doi">Còn dưới mức này là đói.</param>
/// <param name="QuaDem">Ngủ một đêm thì bớt chừng này phút no, đi ngủ sớm hay muộn cũng vậy.</param>
/// <param name="DoiDi">Đang đói thì tốc độ đi nhân với số này.</param>
/// <param name="DoiLam">Đang đói thì thời gian làm một việc nhân với số này.</param>
/// <param name="HoiMoiGio">Đứng nghỉ một giờ trong game thì hồi chừng này sức.</param>
/// <param name="HoiKhiLam">Đang đi hoặc đang làm thì chỉ hồi chừng này phần.</param>
/// <param name="HoiKem">Đói, mưa ướt hoặc rét thì hồi sức nhân với số này.</param>
/// <param name="HoiBenBep">Đứng gần bếp lửa thì hồi sức nhân với số này, và không còn sợ mưa rét.</param>
/// <param name="TamBep">Gần bếp là cách nhiều nhất chừng này ô.</param>
/// <param name="NguDoi">Đi ngủ lúc đói thì sáng ra chỉ có chừng này phần sức.</param>
/// <param name="MuaRet">Những mùa trời rét.</param>
/// <param name="TonSuc">Việc nặng nào tốn bao nhiêu sức. Việc không ghi là việc nhẹ.</param>
/// <param name="AnNgay">Món nào ăn được ngay khi đang ôm trên tay, mỗi miếng một đơn vị.</param>
public sealed record ChiSoSinhTon(
    int BungDay, int BungDau, int Doi, int QuaDem, double DoiDi, double DoiLam,
    double SucDay, double HoiMoiGio, double HoiKhiLam, double HoiKem, double HoiBenBep, int TamBep, double NguDoi,
    IReadOnlyList<string> MuaRet, IReadOnlyDictionary<string, double> TonSuc, IReadOnlyDictionary<string, BuaAn> AnNgay);

/// <summary>Thứ ăn vào thì no và lại sức.</summary>
public interface IMonNo
{
    /// <summary>Thêm chừng này phút no.</summary>
    int No { get; }

    /// <summary>Lại ngay chừng này sức.</summary>
    double Suc { get; }
}

public sealed record BuaAn(int No, double Suc = 0) : IMonNo;

/// <summary>Một món nấu ở bếp lửa, nguyên liệu lấy từ kho của làng, nấu xong ăn luôn.</summary>
/// <param name="Ca">Thêm chừng này con cá, loài nào cũng được.</param>
/// <param name="LoiThe">Ăn món này thì được lợi gì trong mấy giờ. Null thì chỉ no.</param>
public sealed record MonAn(string Id, IReadOnlyDictionary<string, int> Vao, int No, double Suc, int Ca = 0, LoiThe? LoiThe = null, bool PhaiHoc = false) : IDefinition, IMonNo;

/// <param name="Loai">Một trong <see cref="RuleIds.MealGains"/>.</param>
/// <param name="HeSo">Tốc độ đi, sức hồi, hoặc sức phải tốn nhân với số này.</param>
/// <param name="Phut">Kéo dài chừng này phút trong game, tới hết ngày là thôi.</param>
public sealed record LoiThe(string Loai, double HeSo, int Phut);

public sealed record Mon(string Id, string Loai) : IDefinition;

/// <summary>Công cụ: có rồi là dùng được mãi, không chiếm ô túi.</summary>
/// <param name="CoSan">Có từ đầu ván. Không thì phải có người tặng, xem <see cref="DanLang.Tang"/>.</param>
/// <param name="SucGanh">Có công cụ này thì người chơi ôm được chừng này đơn vị.</param>
/// <param name="Am">Mưa và mùa đông không còn làm chậm hồi sức.</param>
public sealed record CongCu(string Id, bool CoSan, int? SucGanh = null, bool Am = false, CanCau? Cau = null, CanCung? Cung = null) : IDefinition;

/// <summary>Riêng cung.</summary>
/// <param name="Tam">Bắn xa nhất chừng này ô.</param>
/// <param name="Ben">Số phát trước khi hỏng.</param>
public sealed record CanCung(int Tam, int Ben, SuaCan Sua, MuaCan? Mua = null);

/// <summary>Riêng cần câu. Người chơi có cần nào quăng xa nhất thì dùng cần đó.</summary>
/// <param name="Tam">Quăng xa nhất chừng này ô.</param>
/// <param name="GiayCan">Phao chìm trong chừng này giây.</param>
/// <param name="DauDan">Phần bóng cá là con đầu đàn, từ 0 tới 1.</param>
public sealed record CanCau(
    int Tam, double GiayCan, double DauDan, int NhipTo = 0, IReadOnlyList<double>? GiayBot = null, int Ben = 0, IReadOnlyList<int>? Mon = null, MuaCan? Mua = null, SuaCan? Sua = null);

/// <summary>Bán cần: ai bán, giá xu, hàng phải góp thêm, và phải câu đủ mấy loài người ấy mới chịu bán.</summary>
public sealed record MuaCan(string Cua, int Xu, int SoLoai = 0, IReadOnlyDictionary<string, int>? Do = null);

/// <summary>Sửa cần đã hỏng hẳn, trả bằng xu hoặc bằng hàng trong kho. Mòn ít thì trả ít.</summary>
public sealed record SuaCan(int Xu, IReadOnlyDictionary<string, int> Do);

/// <summary>Một loài thú rừng, chỉ sống ở vùng ghi nó trong <see cref="BanDo.Thu"/>.</summary>
/// <param name="SoCon">Đàn đông nhất chừng này con. Bắt một con thì bớt một, vài đêm lại về một con.</param>
/// <param name="Cung">Bắn được. Không thì chỉ thấy dấu chân, không thấy mặt.</param>
/// <param name="Bay">Sập bẫy được.</param>
/// <param name="TamMat">Ngẩng đầu mà thấy người nhúc nhích trong chừng này ô thì chạy.</param>
/// <param name="TamTai">Đi thường trong chừng này ô thì nó nghe thấy.</param>
/// <param name="Vet">Mỗi ngày để lại chừng này vệt chân.</param>
/// <param name="Gan">Id tài nguyên: vệt chân hay ở gần thứ này. Null thì đâu cũng được.</param>
public sealed record ThuRung(
    string Id, int SoCon, IReadOnlyDictionary<string, int> Ra, bool Cung = false, bool Bay = false, int TamMat = 0, int TamTai = 0,
    IReadOnlyList<ClockRange>? Gio = null, int Vet = 0, string? Gan = null) : IDefinition;

/// <summary>Một món làm ở bàn, xong liền, bằng hàng trong kho làng.</summary>
/// <param name="Mon">Ra một món bỏ túi. Không ghi thì phải ghi <paramref name="CongCu"/>.</param>
/// <param name="CongCu">Ra một công cụ, làm một lần là có mãi.</param>
public sealed record DoNghe(string Id, IReadOnlyDictionary<string, int> Vao, string? Mon = null, string? CongCu = null) : IDefinition;

/// <summary>Luật săn: đặt bẫy, rình và giương cung.</summary>
/// <param name="Bay">Món trong túi dùng làm bẫy.</param>
/// <param name="DiKhe">Đi khẽ thì tốc độ nhân với số này.</param>
/// <param name="GiayAn">Cúi ăn từ mấy tới mấy giây.</param>
/// <param name="GiayNgo">Ngẩng đầu từ mấy tới mấy giây.</param>
/// <param name="GiayChuaRo">Vừa ngẩng đầu, chừng này giây đầu nó chưa nhìn rõ.</param>
/// <param name="TamChay">Lại sát dưới chừng này ô thì nó chạy.</param>
/// <param name="GioTroLai">Thú chạy hay bị bắt thì chừng này giờ trong game sau mới có con ra lại.</param>
/// <param name="TamBan">Giương cung bắn được con thú cách nhiều nhất chừng này ô.</param>
/// <param name="TamKhit">Gần dưới số đầu thì vòng khít lâu nhất, xa tới số sau thì khít ngắn nhất.</param>
/// <param name="GiayKhit">Vòng khít lâu nhất và ngắn nhất bao nhiêu giây.</param>
/// <param name="GiayMo">Tay mỏi: vòng mở ra trong chừng này giây rồi khép lại.</param>
/// <param name="GiayNgoKhiNgam">Đang giương cung mà nó ngẩng đầu thì còn chừng này giây.</param>
public sealed record ChiSoSan(
    string Bay, double DiKhe, IReadOnlyList<double> GiayAn, IReadOnlyList<double> GiayNgo, double GiayChuaRo, double TamChay, int GioTroLai,
    int TamBan, IReadOnlyList<int> TamKhit, IReadOnlyList<double> GiayKhit, double GiayMo, double GiayNgoKhiNgam,
    int BayNhieuNhat, double TrungTrenVet, double TrungChoKhac, int VeLaiDem);

/// <summary>Cá bí mật: không nằm trong các bóng thường, chỉ hiện ở một vùng, đúng giờ đúng trời.</summary>
/// <param name="Can">Phải có cần này nó mới chịu cắn.</param>
/// <param name="Nhip">Số lần sủi bọt phải bắt đúng.</param>
public sealed record CaCu(string Vung, string Can, int Nhip);

/// <summary>Một loài cá câu được. Mỗi điều không ghi thì lúc nào cũng cắn.</summary>
/// <param name="Nuoc">Những ô đất có nước mà loài này sống.</param>
/// <param name="Gio">Chỉ cắn từ giờ này tới trước giờ kia, riêng 24:00 thì tính cả đúng giờ đó vì đồng hồ dừng ở đó.</param>
/// <param name="MuaRoi">Chỉ cắn ngày mưa.</param>
/// <param name="HeSo">Lớn thì hay gặp.</param>
public sealed record Ca(
    string Mon, IReadOnlyList<string> Nuoc, IReadOnlyList<string> Mua, int HeSo, IReadOnlyList<ClockTime>? Gio = null, bool MuaRoi = false,
    string Co = "nho", IReadOnlyList<int>? Dai = null, int Nang = 0, CaCu? Cu = null)
{
    /// <summary>Số gam của con dài chừng này xăng-ti-mét: nặng theo lập phương chiều dài.</summary>
    public int Grams(int length) => Dai is not { } range || length <= 0 ? 0 : (int)Math.Round(Nang * Math.Pow(length / (double)range[1], 3));

    /// <summary>Cỡ bóng: 0 nhỏ, 1 vừa, 2 to.</summary>
    public int Size() => Math.Max(0, Array.IndexOf(RuleIds.FishSizes, Co));

    private static readonly ClockTime Midnight = new(24 * 60);

    public bool Bites(string water, string season, ClockTime now, bool raining) => Nuoc.Contains(water) && Mua.Contains(season) && (raining || !MuaRoi)
        && (Gio is not { } hours || now >= hours[0] && (now < hours[1] || hours[1] == Midnight));
}

/// <param name="Ngap">Ruộng lúc nào cũng có nước: không cần tưới, và chỉ gieo được cây có <c>ngap</c>.</param>
/// <param name="Cau">Nước có cá, đứng cạnh thì thả câu được.</param>
/// <param name="TheoMua">Tới mùa này thì thành loại nền kia, như ruộng nước mùa đông rút cạn. Chỉ đổi cây gieo được, không đổi chỗ đi, chỗ dựng.</param>
/// <param name="Tren">Nằm trên một nền khác, như cầu tre và đá lội trên suối: vẽ nền ấy rồi mới vẽ nó.</param>
public sealed record ODat(
    char KyHieu, string Id, bool Di, bool Xay, bool Gieo, bool Ngap = false, bool Cau = false, IReadOnlyDictionary<string, string>? TheoMua = null, string? Tren = null, string? Gian = null) : IDefinition;

/// <param name="Nen">Ô đất nằm dưới, còn lại sau khi lấy hết.</param>
/// <param name="MocLai">Null thì không bao giờ có lại.</param>
/// <param name="CanCongCu">Null là lấy được bằng tay không.</param>
public sealed record TaiNguyen(
    char KyHieu, string Id, bool Di, string Nen, string Viec, IReadOnlyDictionary<string, int> Ra, MocLai? MocLai = null, string? CanCongCu = null, IReadOnlyList<string>? Mua = null) : IDefinition;

/// <summary>Có lại sau chừng đó đêm, hoặc sáng sau một ngày mưa.</summary>
/// <param name="Phan">Như cua ốc: mỗi sáng chỉ chừng này phần số chỗ có, từ 0 tới 1, và mỗi hôm ở những chỗ khác nhau.</param>
public sealed record MocLai(int? SoDem = null, bool SauMua = false, double? Phan = null);

/// <param name="CacMua">Các mùa đã làm xong nội dung, theo thứ tự. Hết mùa cuối thì quay về mùa đầu.</param>
/// <param name="NgayMua">Theo mùa: những ngày mưa trong mùa, đếm từ 1. Mùa không có ở đây thì không mưa.</param>
public sealed record ThoiTiet(int SoNgayMotMua, IReadOnlyList<string> CacMua, IReadOnlyDictionary<string, IReadOnlyList<int>> NgayMua)
{
    /// <param name="day">Ngày đếm liền từ đầu ván, như trong bản lưu.</param>
    public string SeasonOf(int day) => CacMua[(day - 1) / SoNgayMotMua % CacMua.Count];

    /// <summary>Ngày thứ mấy trong mùa, đếm từ 1.</summary>
    public int DayOfSeason(int day) => (day - 1) % SoNgayMotMua + 1;

    /// <summary>Năm thứ mấy, đếm từ 1.</summary>
    public int YearOf(int day) => (day - 1) / (SoNgayMotMua * CacMua.Count) + 1;
}

/// <summary>Thuyền buôn: ghé ngày nào, mua gì, bán gì, giá bao nhiêu xu một đơn vị.</summary>
/// <param name="NgayGhe">Theo mùa: những ngày thuyền ghé trong mùa, đếm từ 1.</param>
/// <param name="ThuMua">Hàng thuyền mua của làng.</param>
/// <param name="Ban">Hàng thuyền bán cho người chơi: đồ nhẹ vào túi, vật liệu vào kho làng.</param>
/// <param name="BanVatNuoi">Con giống thuyền bán.</param>
/// <param name="LoThuMua">Mỗi lần bấm thì làng bán chừng này đơn vị, kho còn ít hơn thì bán hết.</param>
/// <param name="LoBan">Mỗi lần bấm thì người chơi mua chừng này đơn vị đồ nhẹ.</param>
/// <param name="LoBanVatLieu">Như trên, cho món phải cất vào kho.</param>
/// <param name="LoRieng">Món nào mua theo lô khác hai số trên thì ghi ở đây, ví dụ cây giống mua từng cây.</param>
public sealed record Thuyen(
    IReadOnlyDictionary<string, IReadOnlyList<int>> NgayGhe,
    IReadOnlyDictionary<string, int> ThuMua,
    IReadOnlyDictionary<string, int> Ban,
    IReadOnlyDictionary<string, int> BanVatNuoi,
    int LoThuMua,
    int LoBan,
    int LoBanVatLieu,
    IReadOnlyDictionary<string, int>? LoRieng = null,
    IReadOnlyList<HanMua>? Han = null,
    int HanMacDinh = 0,
    IReadOnlyList<int>? QuaHan = null)
{
    private HanMua? LimitGroup(string item) => Han?.FirstOrDefault(h => h.Mon.Contains(item));

    /// <summary>Các món chung một hạn thì đếm chung một khóa.</summary>
    public string LimitKey(string item) => LimitGroup(item)?.Chung ?? item;

    /// <summary>Mỗi chỗ mỗi phiên mua đủ giá chừng này đơn vị. Không giới hạn thì là số rất lớn.</summary>
    public int LimitOf(string item) => (LimitGroup(item)?.So ?? HanMacDinh) is > 0 and var limit ? limit : int.MaxValue;

    /// <summary>Giá một đơn vị khi đã quá hạn: một phần của giá gốc, làm tròn, ít nhất 1 xu.</summary>
    public int ReducedPrice(int price) => QuaHan is [var part, var whole] ? Math.Max(1, (int)Math.Round((double)price * part / whole, MidpointRounding.AwayFromZero)) : price;

    /// <summary>Bán <paramref name="amount"/> đơn vị được mấy xu, khi còn <paramref name="left"/> đơn vị đủ giá.</summary>
    public int Total(int price, int left, int amount)
    {
        int full = Math.Clamp(left, 0, amount);
        return full * price + (amount - full) * ReducedPrice(price);
    }

    /// <summary>Mỗi lần bấm thì bán mấy đơn vị món này.</summary>
    public int SellLotOf(string item) => LimitGroup(item)?.TungCon == true ? 1 : LoThuMua;

    /// <summary>Mỗi lần bấm thì mua mấy đơn vị món này.</summary>
    public int LotOf(Mon item) => LoRieng?.GetValueOrDefault(item.Id) is > 0 and var own ? own : item.Loai == RuleIds.DoNhe ? LoBan : LoBanVatLieu;
}

/// <summary>Hạn mua đủ giá của một nhóm hàng, mục 5 của KINH_TE.md.</summary>
/// <param name="Chung">Có tên thì cả nhóm đếm chung một hạn, không thì mỗi món một hạn.</param>
/// <param name="TungCon">Bán từng con, không theo <c>lo_thu_mua</c>.</param>
public sealed record HanMua(int So, IReadOnlyList<string> Mon, string? Chung = null, bool TungCon = false);

/// <summary>Một cấp của làng. Cấp đứng thứ mấy trong tệp thì là cấp mấy, đếm từ 1.</summary>
/// <param name="HoMoi">Số hộ đã dọn về, không tính người ở sẵn từ đầu.</param>
/// <param name="CongTrinh">Số công trình đã dựng xong của từng loại.</param>
/// <param name="Hinh">Công trình đứng làm hình cho cấp này trong sổ việc, chỉ phần hình dùng.</param>
public sealed record CapLang(string Id, int HoMoi, IReadOnlyDictionary<string, int> CongTrinh, string? Hinh = null) : IDefinition;

/// <summary>
/// Hành vi suy từ khóa có mặt: <c>Nguoi</c> là nhà đón hộ, <c>ChoNgu</c> là chỗ ngủ, <c>Nuoi</c> là chuồng,
/// <c>Kho</c> là kho, <c>Phoi</c> là sân phơi, <c>Nuoc</c> là giếng, <c>TuHop</c> là quán, chỗ cả làng ra ngồi lúc nghỉ,
/// <c>CheBien</c> là xưởng, <c>DanNuoc</c> là mương.
/// </summary>
/// <param name="Cua">Cột cửa đếm từ 0. Chỉ công trình đi qua được hoặc có cột đi qua mới không cần cửa.</param>
/// <param name="CapLang">Làng phải tới cấp này mới dựng được.</param>
/// <param name="DiQua">Người đi được lên nền, như sân phơi.</param>
/// <param name="CotDiQua">Cột đi xuyên qua được, đếm từ 0, hai bên vẫn chặn, như lòng cổng.</param>
/// <param name="TrenDuong">Đặt được cả lên đường đi, như cổng làng.</param>
/// <param name="Sang">Có đèn, tối thì soi sáng một vùng nhỏ. Chỉ phần hình dùng.</param>
/// <param name="Phoi">Món còn ướt trải lên đây, qua một ngày nắng thì thành món gì.</param>
/// <param name="MoiSang">Theo mùa: sáng nào ở cửa cũng có sẵn các món này, như sen dưới ao.</param>
/// <param name="ThaTrenNen">Con vật đã ăn thì chơi ngay trên nền, như vịt dưới ao.</param>
/// <param name="DanNuoc">Mương: ruộng cách nhiều nhất chừng này ô khỏi phải tưới, khi mương nối liền tới chỗ có nước.</param>
/// <param name="DiNhanh">Đi trên nền này nhanh gấp mấy lần đất thường.</param>
/// <param name="BacCau">Cầu: đặt được lên nước, dựng xong thì đi lên được. Chỉ đặt ở chỗ mở ra một <see cref="LoiDi"/> chờ nó.</param>
/// <param name="PhienCho">Chợ: ngày phiên thì mua bán được ở cửa.</param>
/// <param name="NauAn">Bếp lửa: đứng ở ô cửa thì nấu ăn được, đứng gần thì ấm.</param>
/// <param name="KetTruyen">Dựng xong công trình này là hết cốt truyện chính, sau đó chơi tiếp tự do.</param>
/// <param name="Rao">Hàng rào: chỉ chắn đường, không có cửa, không có ô nào phải đi tới được, nên nối được thành dãy và quây góc.</param>
/// <param name="Xoay">Cùng công trình này quay hướng kia, nền đảo cột với hàng. Không ghi trong <c>dung_duoc</c>, đi theo cái gốc.</param>
public sealed record CongTrinh(
    string Id,
    string Nhom,
    TileSize KichThuoc,
    IReadOnlyDictionary<string, int> ChiPhi,
    int SoDem,
    int CapLang,
    IReadOnlyList<string> Hinh,
    int? Cua = null,
    bool DiQua = false,
    int? CotDiQua = null,
    bool TrenDuong = false,
    int? Nguoi = null,
    bool ChoNgu = false,
    IReadOnlyDictionary<string, int>? Nuoi = null,
    Kho? Kho = null,
    IReadOnlyDictionary<string, string>? Phoi = null,
    Nuoc? Nuoc = null,
    bool TuHop = false,
    bool Sang = false,
    CheBien? CheBien = null,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? MoiSang = null,
    bool ThaTrenNen = false,
    int? DanNuoc = null,
    double DiNhanh = 1,
    bool BacCau = false,
    PhienCho? PhienCho = null,
    bool KetTruyen = false,
    bool NauAn = false,
    bool NguNho = false,
    bool TrongNha = false,
    string? Gian = null,
    double? Giuong = null,
    double NauNo = 1,
    IReadOnlyDictionary<string, int>? ChiPhiKhac = null,
    IReadOnlyList<string>? LamDo = null,
    bool Rao = false,
    string? Xoay = null,
    NoiChuong? NoiChuong = null) : IDefinition
{
    /// <summary>Chuồng này nuôi được mấy con loài ấy, đã nới hay chưa.</summary>
    public int CapacityOf(string animal, bool widened) => (Nuoi?.GetValueOrDefault(animal) ?? 0) + (widened ? NoiChuong?.Them.GetValueOrDefault(animal) ?? 0 : 0);

    /// <summary>Ô cửa, nằm ngay dưới nền, khi ô trên trái của nền là <paramref name="origin"/>. Chỉ gọi khi có cửa.</summary>
    public Tile DoorAt(Tile origin) => new(origin.X + Cua!.Value, origin.Y + KichThuoc.Rows);

    /// <summary>Ô lúc nào cũng phải đi tới được: ô cửa, hoặc một ô đi được của nền nếu không có cửa. Cầu thì là chỗ bước lên ở bờ bên trái.</summary>
    public Tile AccessAt(Tile origin) => BacCau ? new Tile(origin.X - 1, origin.Y + KichThuoc.Rows - 1)
        : Cua == null ? origin with { X = origin.X + (CotDiQua ?? 0) } : DoorAt(origin);

    /// <summary>Dựng xong chưa, sau chừng đó đêm. Chưa xong thì chưa dùng được vào việc gì.</summary>
    public bool IsFinished(int nights) => nights >= SoDem;

    /// <summary>Mọi ô nền, khi ô trên trái là <paramref name="origin"/>.</summary>
    public IEnumerable<Tile> FootprintAt(Tile origin) => KichThuoc.TilesFrom(origin);

    /// <summary>Các ô nền không đi qua được.</summary>
    public IEnumerable<Tile> BlockedAt(Tile origin) => DiQua ? [] : FootprintAt(origin).Where(t => t.X - origin.X != CotDiQua);

    /// <summary>Nền đất này có đặt lên được không.</summary>
    public bool FitsOn(ODat ground) => ground.Xay || TrenDuong && ground is { Di: true, Gieo: false } || BacCau && (ground.Cau || ground is { Di: true, Gieo: false });

    /// <summary>Ô có trong tầm của công trình này không: tính từ tâm nền tới điểm gần nhất của ô.</summary>
    public bool Reaches(Tile origin, Tile t, double range)
    {
        double x = origin.X + KichThuoc.Cols / 2.0, y = origin.Y + KichThuoc.Rows / 2.0;
        double dx = x - Math.Clamp(x, t.X, t.X + 1), dy = y - Math.Clamp(y, t.Y, t.Y + 1);
        return dx * dx + dy * dy <= range * range;
    }
}

/// <summary>Có nước gần ruộng thì mỗi lần tưới được nhiều ô hơn.</summary>
/// <param name="ThemO">Tưới một ô thì mỗi bên ướt thêm chừng này ô.</param>
public sealed record Nuoc(double Tam, int ThemO);

public sealed record Kho(IReadOnlyList<string> Loai, int SucChua, double Tam);

/// <summary>Chợ. Giá gốc là giá của thuyền buôn; món thuyền không mua, như đồ nấu, thì ghi giá ở đây.</summary>
/// <param name="NgayHop">Theo mùa: những ngày họp phiên, đếm từ 1. Có người ngồi chợ, xem <see cref="DanLang.NgoiCho"/>, thì ngày thường cũng bán, theo giá gốc.</param>
/// <param name="GiaHon">Ngày phiên bán được giá gấp chừng này lần, làm tròn lên.</param>
/// <param name="ThuMua">Giá gốc của những món chỉ chợ mua.</param>
/// <param name="Ban">Chợ bán gì, một đơn vị giá mấy xu.</param>
public sealed record PhienCho(
    IReadOnlyDictionary<string, IReadOnlyList<int>> NgayHop, double GiaHon, IReadOnlyDictionary<string, int> ThuMua, IReadOnlyDictionary<string, int> Ban);

/// <summary>Xưởng: mỗi ngày làm một lần, lấy nguyên liệu từ kho, sáng hôm sau có hàng ở cửa.</summary>
/// <param name="SoMe">Một lần làm nhiều nhất chừng này mẻ.</param>
/// <param name="CongThuc">Làm được nhiều thứ thì làm thứ mà kho đang ít hơn.</param>
/// <param name="DeLai">Dân tự làm thì chừa lại trong kho chừng này, để người chơi còn vật liệu dựng nhà.</param>
/// <param name="DuLaNghi">Làng đã có chừng này món chính thì dân thôi làm món đó, kẻo đầy kho.</param>
public sealed record CheBien(int SoMe, IReadOnlyList<CongThuc> CongThuc, IReadOnlyDictionary<string, int>? DeLai = null, int? DuLaNghi = null);

/// <summary>Một mẻ. Món đứng đầu <c>Ra</c> là món chính.</summary>
public sealed record CongThuc(IReadOnlyDictionary<string, int> Vao, IReadOnlyDictionary<string, int> Ra);

/// <param name="Hat">Món trong túi dùng để gieo cây này.</param>
/// <param name="Mua">Chỉ gieo được trong các mùa này.</param>
/// <param name="Ngap">Chỉ gieo được ở ruộng nước.</param>
/// <param name="MocLaiSau">Cắt xong mọc lại, chừng này đêm sau lại cắt được. Null là gặt xong thì hết.</param>
/// <param name="Cham">Việc chăm thêm: làm thì được nhiều hơn, bỏ qua thì vẫn đủ <c>ra</c>.</param>
/// <param name="DoiCong">Chín rộ thì cả làng ra gặt chung, xem <see cref="ChiSoDoiCong"/>.</param>
public sealed record Cay(
    string Id, string Hat, IReadOnlyList<string> Mua, int SoDemChin, IReadOnlyDictionary<string, int> Ra, bool Ngap = false, int? MocLaiSau = null,
    IReadOnlyList<ChamCay>? Cham = null, bool DoiCong = false) : IDefinition;

/// <summary>Một việc chăm cây, mỗi vụ một lần, làm một ô là xong cả đám liền nhau.</summary>
/// <param name="Viec">Tên việc của phím E, cũng là khóa trong <c>giay_lam</c>.</param>
/// <param name="TuDem">Làm được từ lúc cây đã lớn chừng này đêm.</param>
/// <param name="DenDem">Cây lớn quá chừng này đêm thì thôi, không làm cũng không sao.</param>
/// <param name="Them">Mỗi ô gặt được thêm.</param>
/// <param name="CanVat">Vùng này phải nuôi con vật này; thả rồi thì ban ngày nó ở luôn trong ruộng.</param>
/// <param name="Rao">Ruộng rút nước từ lúc làm tới hết <c>DenDem</c>, chỉ phần hình dùng.</param>
public sealed record ChamCay(string Viec, int TuDem, int DenDem, IReadOnlyDictionary<string, int> Them, string? CanVat = null, bool Rao = false)
{
    public bool FitsAt(int grown) => grown >= TuDem && grown <= DenDem;
}

/// <summary>Một mạch chuyện của dân làng, kể nối kỳ mỗi tối một kỳ lúc tụ họp. Người chơi không tới nghe thì kỳ sau vẫn chờ đó.</summary>
/// <param name="Khi">Điều kiện để mở mạch, xét với người nói đầu tiên của kỳ.</param>
/// <param name="Dau">Dấu lạ thấy được trong làng từ trước khi có người kể.</param>
public sealed record MachChuyen(string Id, IReadOnlyList<KyChuyen> Ky, KhiNao? Khi = null, DauLa? Dau = null) : IDefinition;

/// <summary>
/// Dấu lạ của một mạch chuyện: một ngọn đèn, một tiếng động có thật ở một chỗ, mà chưa ai nói vì sao. Người chơi gặp nó trước, nghe chuyện sau.
/// Hình là <c>dau.&lt;id mạch&gt;.png</c>, tiếng khai ở <c>tieng.json</c>, câu hiện ra khi tới gần là <c>dau.&lt;id mạch&gt;</c>.
/// </summary>
/// <param name="Khi">Có từ lúc nào. Không ghi thì có từ đầu ván.</param>
/// <param name="Tu">Trong ngày thì từ giờ này; ngoài giờ thì đèn tắt, tiếng im.</param>
/// <param name="Den">Không tính đúng giờ này, trừ 24:00 vì đồng hồ dừng ở đó.</param>
/// <param name="KhongMua">Trời mưa thì thôi.</param>
/// <param name="HetKy">Nghe xong kỳ này thì hết dấu. Không ghi thì còn mãi.</param>
/// <param name="CongTrinh">Dấu nằm ở cửa loại công trình này. Không ghi thì chỗ nằm ghi trong bản đồ, khóa <c>dau</c>.</param>
/// <param name="Sang">Tỏa sáng như một ngọn đèn.</param>
public sealed record DauLa(KhiNao? Khi = null, ClockTime? Tu = null, ClockTime? Den = null, bool KhongMua = false, int? HetKy = null, string? CongTrinh = null, bool Sang = false);

/// <param name="Noi">Ai nói từng câu, theo thứ tự. Lời nằm ở <c>mach.&lt;id&gt;.&lt;kỳ&gt;</c>, các câu cách nhau bằng dấu <c>|</c>.</param>
/// <param name="Khi">Như <see cref="MachChuyen.Khi"/>, riêng cho kỳ này.</param>
public sealed record KyChuyen(IReadOnlyList<string> Noi, KhiNao? Khi = null);

/// <summary>Nền nhà hoang, dọn từng lớp từ trên xuống.</summary>
/// <param name="QuaDem">Mỗi ngày chỉ dọn xong được một lớp, để sáng nào cũng có thứ đáng xem.</param>
public sealed record NenHoang(string Id, TileSize KichThuoc, IReadOnlyList<LopNen> Lop, bool QuaDem = false) : IDefinition
{
    public IEnumerable<Tile> FootprintAt(Tile origin) => KichThuoc.TilesFrom(origin);
}

/// <summary>Người chơi được chọn dáng vẻ nào, mục 6.3 của ART_UI_SPEC.md. Lựa chọn đầu tiên của mỗi danh sách là mặc định.</summary>
/// <param name="Ten">Tên mặc định.</param>
/// <param name="TenDaiNhat">Tên dài nhất chừng này chữ.</param>
public sealed record DangNguoi(string Ten, int TenDaiNhat, IReadOnlyList<string> GuongMat, IReadOnlyList<string> KieuToc, IReadOnlyList<string> MauToc, IReadOnlyList<string> MauAo, IReadOnlyList<string>? MauNhuom = null)
{
    /// <summary>Mọi màu áo mặc được: năm màu chọn lúc đầu và các màu nhuộm thêm ở phố.</summary>
    public IEnumerable<string> EveryShirt => MauAo.Concat(MauNhuom ?? []);
}

/// <param name="Nhat">Số nhát để dọn xong lớp này.</param>
public sealed record LopNen(string Id, int Nhat, IReadOnlyDictionary<string, int> Ra);

/// <param name="AnThay">Thức ăn khác cũng ăn được. Kho có nhiều thứ thì ăn thứ đang dư nhất.</param>
/// <param name="CayThem">Hôm nay đã ăn thì kéo cày: gieo một ô là mỗi bên được thêm chừng này ô.</param>
public sealed record VatNuoi(
    string Id, string Chuong, IReadOnlyDictionary<string, int> An, IReadOnlyDictionary<string, int> Ra,
    IReadOnlyList<IReadOnlyDictionary<string, int>>? AnThay = null, int CayThem = 0,
    int AnChung = 1, int NgayNon = 0, int TuoiGiong = 0, IReadOnlyList<GiaTuoi>? BanSong = null, GiaTuoi? BanThit = null,
    int HanSong = 0, int HanThit = 0, ApTrung? Ap = null, SinhCon? De = null) : IDefinition
{
    public IEnumerable<IReadOnlyDictionary<string, int>> Foods() => [An, .. AnThay ?? []];

    /// <summary>Tuổi của con này có ý nghĩa, nên mới phải ghi vào bản lưu.</summary>
    public bool TracksAge => NgayNon > 0 || BanSong != null || BanThit != null || De != null;

    /// <summary>Bán sống được mấy xu ở tuổi này, null nếu còn non quá.</summary>
    public int? LivePrice(int age) => BanSong?.Where(g => age >= g.Tuoi).MaxBy(g => g.Tuoi)?.Gia;

    public int? MeatPrice(int age) => BanThit is { } meat && age >= meat.Tuoi ? meat.Gia : null;
}

/// <summary>Đủ tuổi này thì bán được giá này.</summary>
public sealed record GiaTuoi(int Tuoi, int Gia);

/// <summary>Bỏ <paramref name="So"/> món vào ổ, <paramref name="Dem"/> đêm thì nở <paramref name="Con"/> con.</summary>
public sealed record ApTrung(string Mon, int So, int Dem, int Con);

/// <summary><paramref name="Me"/> con lớn cùng được ăn đủ <paramref name="NgayAn"/> ngày thì đẻ <paramref name="Con"/> con.</summary>
public sealed record SinhCon(int NgayAn, int Con, int Me = 1);

/// <summary>Trả xu một lần, chuồng nuôi thêm được mà không to ra.</summary>
public sealed record NoiChuong(int Gia, IReadOnlyDictionary<string, int> Them);

/// <param name="VeKhi">Null là ở sẵn trong làng từ đầu, nhà ghi trong bản đồ.</param>
/// <param name="BotDem">Có người này ở làng thì công trình xong sớm hơn chừng này đêm, nhưng vẫn mất ít nhất một đêm.</param>
/// <param name="ThemSucGanh">Người này về làng thì người chơi mang thêm được chừng này mỗi chuyến.</param>
/// <param name="NhanDoCu">Những món đồ cũ người này muốn xem lại; đưa món nào thì được nghe chuyện của món đó.</param>
/// <param name="DapLe">Đồ nhẹ người này cho lại khi nhận một món đồ cũ, theo id của món đó.</param>
/// <param name="Tang">Công cụ người này cho, khi đã ở làng đủ lâu.</param>
/// <param name="ViecVat">Việc làm cho có lúc rảnh trong giờ làm, lần lượt từng dòng. Null thì đứng chờ việc.</param>
/// <param name="LichMua">Lịch của ngày mưa. Null thì như ngày thường.</param>
/// <param name="Thich">Những món người này thích được tặng.</param>
/// <param name="Bieu">Quà người này để trước cửa nhà người chơi khi đã thân.</param>
/// <param name="ThichGan">Loại công trình mà người này thích ở gần.</param>
/// <param name="TrongXuong">Loại xưởng người này trông: trong giờ làm, đủ nguyên liệu thì tự ra làm.</param>
/// <param name="NgoiCho">Loại chợ người này ngồi bán: nhờ vậy ngày thường ra chợ cũng mua bán được.</param>
/// <param name="MoiSang">Theo mùa: sáng nào người này cũng để sẵn các món này ở cửa nhà mình, như mẻ cá đánh từ đêm.</param>
/// <param name="DonNguoiMoi">Có hộ mới dọn về thì người này bỏ việc đang làm, ra cửa nhà mới đón.</param>
/// <param name="ThichViec">Việc vặt người này thích, một <c>dang</c> trong <c>viec_vat</c>: cứ rảnh là làm việc ấy nhiều hơn.</param>
/// <param name="MoiAn">Thấy người chơi đói thì mời một bát, mỗi ngày một lần, không lấy tiền.</param>
/// <param name="Loi">Những điều người này hay nói, xếp từ đáng nói nhất. Null thì không bắt chuyện được.</param>
public sealed record DanLang(
    string Id,
    IReadOnlyList<MucLich> Lich,
    VeKhi? VeKhi = null,
    int BotDem = 0,
    int ThemSucGanh = 0,
    IReadOnlyList<string>? NhanDoCu = null,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? DapLe = null,
    IReadOnlyList<LoiThoai>? Loi = null,
    IReadOnlyList<QuaCongCu>? Tang = null,
    IReadOnlyList<ViecVat>? ViecVat = null,
    IReadOnlyList<MucLich>? LichMua = null,
    IReadOnlyList<string>? Thich = null,
    string? ThichGan = null,
    bool DonNguoiMoi = false,
    string? TrongXuong = null,
    string? NgoiCho = null,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>>? MoiSang = null,
    IReadOnlyDictionary<string, int>? Bieu = null,
    string? ThichViec = null,
    BuaAn? MoiAn = null,
    GioHang? GioHang = null,
    BuoiGiup? Buoi = null,
    string? TraThe = null,
    IReadOnlyList<string>? LoiLeu = null) : IDefinition
{
    /// <summary>Việc trong lịch lúc này: dòng cuối cùng đã tới giờ.</summary>
    public string DoingAt(ClockTime time, bool raining) => (raining && LichMua != null ? LichMua : Lich).Last(l => l.Tu <= time).Lam;
}

/// <param name="Dang">Động tác, chỉ phần hình dùng.</param>
/// <param name="Gan">Loại nơi, một trong <see cref="RuleIds.ChorePlaces"/>, hoặc id một loại công trình: làng chưa có thì bỏ qua việc này.</param>
public sealed record ViecVat(string Dang, string Gan);

/// <param name="SauNgay">Về làng được chừng này ngày thì tặng.</param>
/// <param name="SoLoai">Người chơi còn phải câu đủ chừng này loài cá.</param>
public sealed record QuaCongCu(string CongCu, int SauNgay, int SoLoai = 0);

/// <param name="CongTrinh">Làng phải có công trình này đã xong. Ngoài ra lúc nào cũng cần một căn nhà trống.</param>
/// <param name="ThuTu">Chỉ có một căn nhà trống mà nhiều người cùng về được thì ai có số nhỏ hơn về trước.</param>
/// <param name="OCung">Người nhà của người này: về ở chung một nhà, nên không cần nhà trống, chỉ cần người ấy đang ở làng và nhà còn chỗ.</param>
public sealed record VeKhi(string CongTrinh, int ThuTu = 0, string? OCung = null);

/// <summary>
/// Một ngày hội của làng, năm nào cũng có. Chưa đủ công trình thì hôm đó là ngày thường. Hội chỉ để vui: không bắt ai dự, không
/// thưởng, không mất gì khi bỏ lỡ.
/// </summary>
/// <param name="Mua">Mùa có hội. Null cùng với <c>Ngay</c> là không theo lịch: bữa cơm mới, có người mời thì mới có.</param>
/// <param name="Ngay">Ngày thứ mấy trong mùa.</param>
/// <param name="ChuTri">Người nhắc cả làng từ hôm trước và nhận đồ góp.</param>
/// <param name="Can">Làng phải dựng xong những công trình này.</param>
/// <param name="Tai">Hội họp trước công trình này; phải có trong <c>can</c>. Hội không theo lịch thì chưa có cũng được, lúc đó họp ở chỗ làng hay tụ.</param>
/// <param name="Buoi">Cả làng làm gì từ mỗi giờ, thay cho lịch của từng người.</param>
/// <param name="Gop">Những thứ người chơi góp được.</param>
/// <param name="Bay">Đồ bày ở chỗ hội.</param>
/// <param name="MoiNha">Sáng hôm sau trước cửa mỗi nhà có người ở có chừng này.</param>
public sealed record NgayHoi(
    string Id, string ChuTri, IReadOnlyList<string> Can, string Tai, IReadOnlyList<BuoiHoi> Buoi, IReadOnlyList<GopHoi> Gop, IReadOnlyList<DoBay> Bay,
    string? Mua = null, int? Ngay = null, IReadOnlyDictionary<string, int>? MoiNha = null) : IDefinition;

/// <summary>Từ giờ này cả làng làm gì.</summary>
/// <param name="Kieu">Một trong <see cref="RuleIds.FestivalParts"/>.</param>
/// <param name="Dang">Động tác của mọi người. Null thì đứng chuyện trò.</param>
/// <param name="Rieng">Động tác riêng của vài người, thay cho <c>Dang</c>.</param>
/// <param name="Tai">Buổi này dời sang trước công trình khác.</param>
/// <param name="Cam">Món mọi người cầm trên tay, chỉ phần hình dùng.</param>
/// <param name="DanDau">Người đi đầu đám rước.</param>
public sealed record BuoiHoi(ClockTime Tu, string Kieu, string? Dang = null, IReadOnlyDictionary<string, string>? Rieng = null, string? Tai = null, string? Cam = null, string? DanDau = null);

/// <summary>Một thứ người chơi góp cho hội, lấy từ kho của làng hoặc từ tiền. Đổi lại chỗ hội bày đẹp hơn, ngoài ra không được gì.</summary>
public sealed record GopHoi(string Id, IReadOnlyDictionary<string, int>? Mon = null, int Xu = 0);

/// <summary>Một lời nhờ của dân làng: cần vài món trong kho. Không có hạn, bỏ qua không mất gì.</summary>
/// <param name="Mua">Chỉ dán trong các mùa này. Null là mùa nào cũng được.</param>
/// <param name="Can">Công trình phải có trước, vì nhờ nó mới có món này.</param>
/// <param name="Tra">Món người ấy đưa lại.</param>
public sealed record LoiNho(string Id, string Nguoi, IReadOnlyDictionary<string, int> Mon, IReadOnlyList<string>? Mua = null, string? Can = null, IReadOnlyDictionary<string, int>? Tra = null) : IDefinition;

/// <summary>Đích của một việc trong sổ. Loại đếm việc thì cộng dồn từ đầu ván, loại còn lại nhìn thẳng vào làng lúc này.</summary>
/// <param name="Loai">Một trong <see cref="RuleIds.CountedGoals"/> hoặc <see cref="RuleIds.VillageGoals"/>.</param>
/// <param name="So">Đủ chừng này là xong.</param>
/// <param name="Ten">Việc nào của phím E, công trình nào, hay người nào, tùy loại. Với <c>cau_ca</c> là <see cref="RuleIds.CaMua"/>. Null là loại không cần.</param>
/// <param name="Muc">Riêng <c>than_thiet</c>: thân với <c>So</c> người tới mức này.</param>
public sealed record Dich(string Loai, int So = 1, string? Ten = null, int? Muc = null)
{
    /// <summary>Tên của số đếm, với loại đếm việc.</summary>
    public string Counter() => Ten == null ? Loai : $"{Loai}.{Ten}";
}

/// <summary>Một việc trong sổ, làm một lần. Không có hạn. Đủ là tự xong, không phải đi nhận hay đi trả.</summary>
/// <param name="Chuong">0 là việc đầu tiên, làm lần lượt theo thứ tự trong tệp. Từ 1 là việc của làng, hiện khi làng tới cấp ấy.</param>
/// <param name="Nguoi">Người thân thêm <c>Diem</c> điểm khi xong.</param>
/// <param name="Thuong">Đồ nhẹ vào túi, thứ khác vào kho, kho hết chỗ thì nằm trước cửa nhà mình.</param>
/// <param name="Don">Có người này thì đây là lời đồn: sổ chỉ ghi một câu úp mở của họ, không nói phải làm gì, tới lúc thử ra mới biết.</param>
public sealed record NhiemVu(string Id, int Chuong, Dich Dich, string? Nguoi = null, int Diem = 0, IReadOnlyDictionary<string, int>? Thuong = null, string? Don = null) : IDefinition;

/// <summary>Một gợi ý cho hôm nay. Sang ngày thì đổi gợi ý khác, làm hay không cũng không sao.</summary>
/// <param name="Nguoi">Người gợi ý, phải đang ở làng.</param>
/// <param name="Khi">Thêm điều kiện ngoài việc hôm nay làm được.</param>
public sealed record ViecNgay(string Id, string Nguoi, Dich Dich, KhiNao? Khi = null, IReadOnlyDictionary<string, int>? Thuong = null) : IDefinition;

/// <summary>Một việc cả làng góp chung. Góp đủ thì sáng hôm sau món đồ đứng trong làng, dời đi đâu cũng được.</summary>
/// <param name="Id">Cũng là id của món đồ trong <c>cong_trinh</c>.</param>
/// <param name="Mach">Nghe hết mạch chuyện này thì mở. Người kể chuyện là người mừng nhất khi xong.</param>
/// <param name="Can">Góp những gì, <see cref="RuleIds.Xu"/> là tiền.</param>
/// <param name="Diem">Mỗi người trong chuyện thân thêm chừng này điểm.</param>
/// <param name="Gan">Đặt gần công trình này. Null, hoặc làng chưa có, thì gần chỗ cả làng hay tụ.</param>
public sealed record ViecChung(string Id, string Mach, IReadOnlyDictionary<string, int> Can, int Diem, string? Gan = null) : IDefinition;

/// <param name="Hinh">Tên hình, chỉ phần hình dùng.</param>
/// <param name="O">Lệch khỏi giữa chỗ hội chừng này ô; vướng thì bày ở ô trống gần đó.</param>
/// <param name="Tai">Bày trước công trình này thay vì chỗ hội.</param>
/// <param name="Tren">Bày ngay trên nền công trình, <c>O</c> tính từ ô trên trái của nó.</param>
/// <param name="Gop">Chỉ có khi người chơi đã góp thứ này.</param>
/// <param name="Tu">Đúng ngày hội, từ giờ này mới bày. Null là treo sẵn từ lúc lên đèn hôm trước.</param>
/// <param name="Sang">Tối thì phát sáng, chỉ phần hình dùng.</param>
public sealed record DoBay(string Hinh, Tile O, string? Tai = null, bool Tren = false, string? Gop = null, ClockTime? Tu = null, bool Sang = false);

/// <param name="Khi">Null thì lúc nào nói cũng hợp.</param>
public sealed record LoiThoai(string Id, KhiNao? Khi = null);

/// <summary>Lúc nào một câu còn hợp. Ghi nhiều điều thì phải đúng hết.</summary>
/// <param name="TuNgay">Từ ngày này trở đi. Có <c>TrongMua</c> thì là ngày trong mùa, để năm nào cũng nói lại; không thì đếm từ đầu ván.</param>
/// <param name="DenNgay">Hết ngày này thì thôi, đếm như <c>TuNgay</c>.</param>
/// <param name="Mua">Chỉ ngày mưa.</param>
/// <param name="Thuyen">Chỉ ngày thuyền buôn đang đậu ở bến.</param>
/// <param name="TrongMua">Chỉ trong mùa này.</param>
/// <param name="DangDung">Làng đang dựng dở một công trình.</param>
/// <param name="CoCongTrinh">Làng đã dựng xong loại này.</param>
/// <param name="ChuaCoCongTrinh">Làng chưa có loại này, kể cả đang dựng.</param>
/// <param name="CoNguoi">Người này đã ở làng.</param>
/// <param name="ChuaCoNguoi">Người này chưa về.</param>
/// <param name="DaTrao">Món đồ cũ này đã trao rồi.</param>
/// <param name="ThanThiet">Đã thân với người này từ mức này trở lên.</param>
/// <param name="GanThuThich">Nhà người này ở gần thứ ghi trong <c>thich_gan</c>.</param>
/// <param name="Hoi">Hôm nay làng mở hội này.</param>
/// <param name="TruocHoi">Mai làng mở hội này.</param>
public sealed record KhiNao(
    int? TuNgay = null,
    int? DenNgay = null,
    bool Mua = false,
    bool Thuyen = false,
    bool DangDung = false,
    string? CoCongTrinh = null,
    string? ChuaCoCongTrinh = null,
    string? CoNguoi = null,
    string? ChuaCoNguoi = null,
    string? DaTrao = null,
    int? ThanThiet = null,
    int? SoLoai = null,
    string? DaCau = null,
    string? ChuaCau = null,
    bool GanThuThich = false,
    string? TrongMua = null,
    string? Hoi = null,
    string? TruocHoi = null);

public sealed record MucLich(ClockTime Tu, string Lam);

public sealed record BanDo(
    string Id,
    string LangId,
    string VungId,
    TileSize KichThuoc,
    Tile LoiVao,
    Tile DiemNghi,
    IReadOnlyList<CongTrinhCoSan> CongTrinh,
    IReadOnlyList<string> Nen) : IDefinition
{
    /// <summary>Các ô dẫn sang vùng khác của cùng một làng.</summary>
    public IReadOnlyList<LoiDi> LoiDi { get; init; } = [];

    /// <summary>Các loài thú rừng sống ở vùng này.</summary>
    public IReadOnlyList<string> Thu { get; init; } = [];

    /// <summary>Các nền nhà hoang có từ đầu. Chưa dọn xong thì chặn đường và không dựng nhà lên được.</summary>
    public IReadOnlyList<NenCoSan> NenHoang { get; init; } = [];

    /// <summary>Chỗ nằm của những dấu lạ trong vùng này, xem <see cref="DauLa"/>.</summary>
    public IReadOnlyList<DauCoSan> Dau { get; init; } = [];

    /// <summary>Lều tạm của những hộ chưa dọn vào làng.</summary>
    public IReadOnlyList<LeuCoSan> Leu { get; init; } = [];

    /// <summary>Chỗ nghỉ riêng của từng người. Ai không có ở đây thì nghỉ ở <see cref="DiemNghi"/>.</summary>
    public IReadOnlyDictionary<string, Tile> ChoNghi { get; init; } = new Dictionary<string, Tile>();

    /// <summary>Ô đứng để mua bán khi thuyền buôn ghé, null nếu vùng này không có bến.</summary>
    public Tile? BenDo { get; init; }

    /// <summary>Vùng này có cho đặt công trình mới hay không.</summary>
    public bool DungNha { get; init; } = true;

    /// <summary>Bên trong một ngôi nhà: không mưa rét, chỉ bày được đồ trong nhà.</summary>
    public bool TrongNha { get; init; }

    /// <summary>Bước vào ô này thì ra khỏi nhà.</summary>
    public Tile? CuaRa { get; init; }
}

/// <param name="Mach">Dấu của mạch chuyện nào.</param>
/// <param name="TuKy">Nghe xong chừng này kỳ thì dấu mới hiện, để một mạch để lại thêm dấu sau mỗi kỳ.</param>
/// <param name="Ten">Tên riêng khi một mạch có nhiều dấu: câu hiện ra là <c>dau.&lt;ten&gt;</c>. Không ghi thì lấy id mạch.</param>
/// <param name="Hinh">Dùng chung hình của dấu khác. Không ghi thì hình là <c>dau.&lt;ten&gt;.png</c>.</param>
public sealed record DauCoSan(string Mach, Tile O, int TuKy = 0, string? Ten = null, string? Hinh = null);

/// <param name="DoCu">Món đồ cũ lộ ra khi dọn xong lớp cuối.</param>
public sealed record NenCoSan(string Loai, Tile O, string DoCu);

/// <summary>Bước vào ô <c>O</c> thì sang vùng <c>Vung</c>, đứng ở ô <c>Toi</c> của vùng đó.</summary>
/// <param name="MoKhi">Null là đi được từ đầu.</param>
public sealed record LoiDi(Tile O, string Vung, Tile Toi, MoKhi? MoKhi = null);

/// <summary>Lối đi chỉ mở khi làng đủ mọi điều ghi ở đây.</summary>
/// <param name="CapLang">Làng tới cấp này.</param>
/// <param name="CongTrinh">Đã dựng xong cây cầu này ở chính vùng có lối đi.</param>
public sealed record MoKhi(int? CapLang = null, string? CongTrinh = null);

/// <param name="DanLang">Những người ở sẵn trong nhà này từ đầu.</param>
public sealed record CongTrinhCoSan(
    string Loai, Tile O, IReadOnlyDictionary<string, int>? Ton = null, IReadOnlyList<string>? VatNuoi = null, IReadOnlyList<string>? DanLang = null);

/// <summary>
/// Những người chơi máy trong bản cùng chơi thử. Ai có <see cref="NguoiBanChoi.Dat"/> thì tự lập cơ ngơi trên mảnh đất của mình, có
/// kho và tiền riêng. Ai không có thì ở lại làng giúp người chơi.
/// </summary>
/// <param name="ChuaLai">Phần cây cỏ và ruộng trống trong làng mà người giúp không đụng tới, từ 0 tới 1.</param>
/// <param name="GiuKho">Người giúp giữ cho kho làng luôn có sẵn chừng này mỗi món, ngoài phần gom cho công trình kế tiếp.</param>
/// <param name="DuTru">Mỗi ngày người giúp kiếm thêm chừng này mỗi món thuyền thu mua, để dành bán chuyến tới.</param>
/// <param name="DuTruRieng">Người tự lập để dành nhiều nhất chừng này mỗi món đem bán.</param>
/// <param name="ChuaXu">Chỉ mua vật liệu và con giống khi sau đó làng còn ít nhất chừng này xu, để luôn có tiền mua hạt.</param>
/// <param name="TranhNguoiChoi">Không giành việc trong khoảng này quanh người chơi, tính bằng ô.</param>
/// <param name="GiayKet">Định một việc mà chừng này giây chưa tới nơi thì coi là kẹt.</param>
/// <param name="DuXu">Làng đã có chừng này xu thì họ thôi bán hàng.</param>
/// <param name="GiayLam">Họ làm mỗi việc mất mấy giây. Lâu hơn người chơi, để kịp nhìn thấy họ đang làm gì.</param>
/// <param name="CongMoiNac">Đóng đục đủ chừng này lần thì công trình cao thêm một nấc ngay trong ngày, không phải chờ qua đêm.</param>
/// <param name="GiayMocLai">Có họ trong làng thì cứ chừng này giây, thứ bị lấy lâu nhất mọc lại, vì cây cỏ của một người không đủ cho cả đám.</param>
/// <param name="BanDau">Đồ nhẹ mỗi người có sẵn trong túi.</param>
/// <param name="KhoDau">Hàng người tự lập mang theo tới đất mới.</param>
/// <param name="CongCu">Công cụ họ mang theo, không phải chờ ai tặng.</param>
/// <param name="DuDinh">Những công trình làng nên có, theo thứ tự. Người giúp gom hàng trước cho chúng, còn đặt ở đâu là việc của người chơi.</param>
/// <param name="Nho">Những điều người chơi nhờ được, mỗi điều gồm các việc phải làm.</param>
/// <param name="DatLang">Phần đất của làng trên bản đồ có nhà người chơi. Người tự lập không lấy cây cỏ ở đây.</param>
public sealed record BanChoi(
    double ChuaLai, IReadOnlyDictionary<string, int> GiuKho, int DuTru, int DuTruRieng, int ChuaXu, int DuXu, int TranhNguoiChoi, double GiayKet, IReadOnlyDictionary<string, double> GiayLam, int CongMoiNac, double GiayMocLai,
    IReadOnlyDictionary<string, int> BanDau, IReadOnlyDictionary<string, int> KhoDau, IReadOnlyList<string> CongCu, IReadOnlyList<string> DuDinh, IReadOnlyDictionary<string, IReadOnlyList<string>> Nho, KhuDat DatLang, IReadOnlyList<ManhDat> Dat, IReadOnlyList<NguoiBanChoi> Nguoi, int SoNguoi, QuenLuat Quen)
{
    public NguoiBanChoi PersonOf(string id) => Nguoi.First(n => n.Id == id);

    /// <summary>Mảnh đất của người này. Null là người ở lại giúp làng.</summary>
    public ManhDat? PlotOf(string id) => Nguoi.FirstOrDefault(n => n.Id == id)?.Dat is { } plot ? Dat[plot - 1] : null;
}

/// <summary>Mảnh đất của một người chơi máy tự lập, nằm trên bản đồ có nhà người chơi.</summary>
/// <param name="Khu">Cả mảnh. Cây trồng và hàng rơi trong này là của chủ đất.</param>
/// <param name="Ruong">Phần ruộng trong mảnh.</param>
/// <param name="Kho">Ô chất hàng riêng, phải để trống.</param>
/// <param name="Dung">Những thứ người này định dựng, theo thứ tự.</param>
public sealed record ManhDat(KhuDat Khu, KhuDat Ruong, Tile Kho, IReadOnlyList<DuKien> Dung);

/// <param name="O">Ô trên trái của nền.</param>
public sealed record DuKien(string Loai, Tile O);

/// <param name="O">Ô trên trái.</param>
public sealed record KhuDat(Tile O, TileSize KichThuoc)
{
    public bool Contains(Tile t) => t.X >= O.X && t.Y >= O.Y && t.X < O.X + KichThuoc.Cols && t.Y < O.Y + KichThuoc.Rows;
}

/// <param name="GiayNghi">Đứng nghĩ từ mấy tới mấy giây giữa hai việc.</param>
/// <param name="Dat">Số thứ tự mảnh đất trong <see cref="BanChoi.Dat"/>, đếm từ 1. Null là ở lại làng giúp người chơi.</param>
/// <param name="Thich">
/// Thích việc nào hơn thì số lớn hơn: việc trên tài nguyên, một trong <see cref="RuleIds.CompanionWork"/>, hoặc một thú vui.
/// Việc không ghi ở đây vẫn làm khi việc mình thích đã hết.
/// </param>
public sealed record NguoiBanChoi(
    string Id, IReadOnlyList<double> GiayNghi, IReadOnlyDictionary<string, double> Thich, int? Dat = null,
    int CanQuen = 1, int ChoNo = 3, IReadOnlyList<ClockTime>? Ranh = null, IReadOnlyList<string>? KhongNhan = null, IReadOnlyList<string>? Qua = null, bool ThichDong = false) : IDefinition;

/// <summary>Luật quen biết giữa người chơi và người chơi máy.</summary>
/// <param name="Muc">Số điểm để thành quen, rồi thành thân.</param>
/// <param name="GioGiup">Nhận lời thì giúp chừng này giờ trong game.</param>
/// <param name="GioTuTap">Từ giờ này, người ưa đông ra chỗ nghỉ của làng.</param>
/// <param name="XinNhieuNhat">Một lần xin nhiều nhất chừng này phần.</param>
public sealed record QuenLuat(IReadOnlyList<int> Muc, int DiemNoi, int DiemTuoi, int DiemTang, int DiemThich, int DiemGiup, int GioGiup, ClockTime GioTuTap, int XinNhieuNhat);

/// <summary>Các id mà mã biết tới vì chúng là luật, không phải nội dung.</summary>
public static class RuleIds
{
    public const string VaoHang = "vao_hang", SapVang = "sap_vang", XemChuong = "xem_chuong";
    public const string BanCung = "cung", SuaCung = "sua_cung";
    public const string BanHat = "hat", BanHangLa = "hang_la", BanRen = "ren", BanMay = "may", BanNhuom = "nhuom", BanAn = "an", BanTin = "tin";
    public const string ConDu = "con_du", GanSat = "gan_sat", HetCo = "het_co", MatDoi = "doi", TinHiem = "hiem:";

    /// <summary>Việc phím E có sẵn. Việc trên tài nguyên lấy thêm từ <see cref="TaiNguyen.Viec"/>.</summary>
    public const string Nhat = "nhat", CatKho = "cat_kho", ChoAn = "cho_an", Ngu = "ngu", Gieo = "gieo", Gat = "gat", Tuoi = "tuoi",
        LayHang = "lay_hang", DonNen = "don_nen", MuaBan = "mua_ban", Phoi = "phoi", NoiChuyen = "noi_chuyen", LamXuong = "che_bien", BonPhan = "bon_phan", XemLoiNho = "xem_loi_nho";

    /// <summary>
    /// Câu cá, mỗi lần bấm là một việc xong ngay: thả câu, đang chờ phao chìm mà bấm thì thả lại, phao chìm mà bấm thì được cá.
    /// </summary>
    public const string CauCa = "cau_ca", ChoCa = "cho_ca", GiatCan = "giat_can", KeoCa = "keo_ca";
    public static readonly string[] FishSizes = ["nho", "vua", "to"];

    /// <summary>Vuốt ve con vật đang ở ngoài chuồng: xong ngay, chỉ để vui.</summary>
    public const string VuotVe = "vuot_ve";

    /// <summary>Khi đang ở làng bạn: để lại quà trước cửa nhà chủ làng, và lên đò về.</summary>
    public const string GuiQua = "gui_qua", VeLang = "ve_lang";

    /// <summary>Mời cả làng ăn bữa cơm mới sau ngày gặt chung.</summary>
    public const string MoiCom = "moi_com";

    /// <summary>Đứng trước bếp lửa: chọn món để nấu.</summary>
    public const string NauAn = "nau_an";
    public const string VaoNha = "vao_nha";
    public const string GianChua = "gian_chua";

    /// <summary>Đứng trước bàn làm đồ: chọn món để làm.</summary>
    public const string LamDo = "lam_do";

    /// <summary>Đưa lại thẻ công thì người ấy giúp theo một trong ba cách: dựng thêm một đêm, tưới ruộng, gánh hàng tới.</summary>
    public const string TraDung = "dung", TraTuoi = "tuoi", TraGanh = "ganh";

    /// <summary>Đặt bẫy xuống ô trống, và gỡ bẫy về túi.</summary>
    public const string DatBay = "dat_bay", GoBay = "go_bay";

    /// <summary>Giương cung và thả tên, bấm là xong ngay. Số giây của <c>giuong_cung</c> là lúc vòng ngắm khép lại.</summary>
    public const string GiuongCung = "giuong_cung", BanTen = "ban_ten";

    /// <summary>
    /// Lợi thế của một bữa ngon: <c>di_nhanh</c> là đi nhanh hơn, <c>ben_suc</c> là việc nặng tốn ít sức hơn, <c>hoi_suc</c> là nghỉ mau
    /// lại sức hơn.
    /// </summary>
    public const string DiNhanh = "di_nhanh", BenSuc = "ben_suc", HoiSuc = "hoi_suc";
    public static IReadOnlyList<string> MealGains { get; } = [DiNhanh, BenSuc, HoiSuc];

    /// <summary>Tên đặt cho con vật dài nhất chừng này chữ.</summary>
    public const int LongestName = 14;

    /// <summary>Phải bấm từng lần, giữ phím E không làm thay được.</summary>
    public static IReadOnlyList<string> FishingActions { get; } = [CauCa, ChoCa, GiatCan, KeoCa];

    /// <summary>Loại món bỏ túi, không ôm trên tay và không vào kho.</summary>
    public const string DoNhe = "do_nhe";

    /// <summary>Loại món còn ướt: ôm trên tay được, nhưng phải phơi khô thì kho mới nhận.</summary>
    public const string DoUot = "do_uot";

    /// <summary>
    /// Việc trong lịch của dân làng: <c>lam_viec</c> là gánh hàng về kho; <c>dung_nha</c> là ra chỗ đang dựng, không có gì
    /// đang dựng thì gánh hàng; <c>cham_vat_nuoi</c> là cho ăn và mang sản phẩm về kho; <c>lam_ruong</c> là
    /// tưới cây, gặt cây chín, xong thì gánh hàng; <c>viec_rieng</c> là chỉ làm việc vặt của mình; <c>tu_hop</c> là ra ngồi chung với cả làng.
    /// </summary>
    public const string LamViec = "lam_viec", DungNha = "dung_nha", ChamVatNuoi = "cham_vat_nuoi", LamRuong = "lam_ruong", ViecRieng = "viec_rieng", Nghi = "nghi", TuHop = "tu_hop", ONha = "o_nha";

    /// <summary>Đang đi hội. Không ghi trong lịch của ai, vì hội thay cho lịch của cả làng.</summary>
    public const string DiHoi = "di_hoi";

    /// <summary>Đang gặt chung cả làng. Cũng không ghi trong lịch của ai.</summary>
    public const string GatChung = "gat_chung";

    /// <summary>
    /// Các kiểu buổi của ngày hội: <c>quanh</c> là đứng quanh chỗ hội làm một việc gì đó; <c>ngoi</c> là ngồi chung chuyện trò;
    /// <c>keo_co</c> là hai phe kéo co, người còn lại đứng xem; <c>ruoc</c> là nối nhau đi từ chỗ hội ra lối xuống bến rồi về;
    /// <c>o_nha</c> là ai về nhà nấy.
    /// </summary>
    public const string Quanh = "quanh", KeoCo = "keo_co", Ruoc = "ruoc";
    public static IReadOnlyList<string> FestivalParts { get; } = [Quanh, Ngoi, KeoCo, Ruoc, ONha];

    /// <summary>Nơi làm việc vặt: quanh cửa kho, quanh cửa chuồng, quanh xưởng mình trông, cạnh một người khác, trên bờ ruộng cạnh cây đang lớn, trên bờ nước gần nhà mình.</summary>
    public const string GanKho = "kho", GanChuong = "chuong", GanNguoi = "nguoi", GanRuong = "ruong", GanXuong = "xuong", GanNuoc = "nuoc";
    public static IReadOnlyList<string> ChorePlaces { get; } = [GanKho, GanChuong, GanNguoi, GanRuong, GanXuong, GanNuoc];

    /// <summary>Đang đứng nói chuyện với người bên cạnh.</summary>
    public const string TanGau = "tan_gau";

    /// <summary>Đang ngồi chơi trước cửa nhà người chơi.</summary>
    public const string SangChoi = "sang_choi";

    /// <summary>Đang ngồi nghỉ một mình.</summary>
    public const string Ngoi = "ngoi";

    /// <summary>Thứ nhìn thấy mà không phải công trình hay ô đất: công trình còn dở, cây chưa chín, bến lúc vắng thuyền.</summary>
    public const string DangDung = "dang_dung", CayDangLon = "cay_dang_lon", BenDo = "ben_do", DangLamXuong = "dang_lam_xuong";
    public static IReadOnlyList<string> Sights { get; } = [DangDung, CayDangLon, BenDo, DangLamXuong, GianChua];

    /// <summary>Đứng trên lối đi chưa mở; ghép với id vùng bên kia.</summary>
    public const string LoiDong = "loi_di.";

    /// <summary>Những việc mất thời gian, phải có trong <c>giay_lam</c>.</summary>
    public static IReadOnlyList<string> TimedActions { get; } = [Nhat, CatKho, ChoAn, Gieo, Gat, Tuoi, DonNen, Phoi, LamXuong, BonPhan];

    /// <summary>Những việc phải hỏi người chơi trước khi làm, nên giữ phím E không làm tới.</summary>
    public static IReadOnlyList<string> AskingActions { get; } = [Ngu, VaoNha, LayHang, MuaBan, NoiChuyen, XemLoiNho, GuiQua, VeLang, NauAn, LamDo];
    public static IReadOnlyList<string> ScheduleActions { get; } = [LamViec, DungNha, ChamVatNuoi, LamRuong, ViecRieng, Nghi, TuHop, ONha];

    /// <summary>Những buổi mà người đó gánh hàng trong tầm kho về, khi không có việc riêng của buổi ấy.</summary>
    public static IReadOnlyList<string> HaulingShifts { get; } = [LamViec, DungNha, LamRuong];

    /// <summary>
    /// Việc không qua phím E: <c>phu_dung</c> là người chơi máy đóng đục ở công trình còn dở cho nó cao lên, <c>cham_ruong</c> là
    /// dân làng nhổ cỏ, vun gốc, chỉ để nhìn.
    /// </summary>
    public const string PhuDung = "phu_dung", ChamRuong = "cham_ruong";
    public static IReadOnlyList<string> SideWork { get; } = [PhuDung, ChamRuong];

    /// <summary>
    /// Thú vui của người chơi máy, không làm đổi gì trong làng: <c>di_dao</c> là đi xem quanh làng, <c>ngoi_choi</c> là đứng hóng
    /// mát ở chỗ nghỉ, <c>tim_ban</c> là tới chỗ người chơi xem họ làm gì.
    /// </summary>
    public const string DiDao = "di_dao", NgoiChoi = "ngoi_choi", TimBan = "tim_ban";
    public static IReadOnlyList<string> CompanionPastimes { get; } = [DiDao, NgoiChoi, TimBan];

    /// <summary>Việc người chơi máy làm được ngoài việc trên tài nguyên.</summary>
    public static IReadOnlyList<string> CompanionWork { get; } = [DungNha, PhuDung, Gieo, Tuoi, Gat, DonNen, ChoAn, MuaBan, Nhat, CauCa];

    /// <summary>Tiền, trong danh sách phải góp của việc chung.</summary>
    public const string Xu = "xu";

    /// <summary>
    /// Đích đếm việc người chơi đã tự tay làm: <c>viec</c> là một việc của phím E, <c>noi_chuyen</c> đếm mỗi người mỗi ngày một lần,
    /// <c>ban_hang</c> đếm số lần bán. Còn <see cref="CauCa"/>, <see cref="VuotVe"/>.
    /// </summary>
    public const string Viec = "viec", TangQua = "tang_qua", GiupNho = "giup_nho", BanHang = "ban_hang";
    /// <summary>Riêng <see cref="CauCa"/>: chỉ đếm loài cá cắn ngày mưa.</summary>
    public const string CaMua = "mua_roi";
    public static IReadOnlyList<string> CountedGoals { get; } = [Viec, NoiChuyen, CauCa, VuotVe, TangQua, GiupNho, BanHang];

    /// <summary>
    /// Đích nhìn vào làng: <c>dat_nha</c> là đã đặt, dù còn dở; <c>dung_xong</c>; <c>ho_moi</c>, <c>cap_lang</c>; <c>than_thiet</c>;
    /// <c>nghe_het</c> là số mạch chuyện đã nghe trọn; <c>viec_chung</c> là số việc chung đã góp đủ; <c>nen_hoang</c> là số nền đã dọn
    /// sạch; <c>qua_ngay</c> là đã sang ngày thứ mấy.
    /// </summary>
    public const string DatNha = "dat_nha", DungXong = "dung_xong", HoMoi = "ho_moi", CapLang = "cap_lang", ThanThiet = "than_thiet",
        NgheHet = "nghe_het", GopChung = "viec_chung", DonXongNen = "nen_hoang", QuaNgay = "qua_ngay";
    public static IReadOnlyList<string> VillageGoals { get; } = [DatNha, DungXong, HoMoi, CapLang, ThanThiet, NgheHet, GopChung, DonXongNen, QuaNgay];

    public static IReadOnlyList<string> Seasons { get; } = ["xuan", "ha", "thu", "dong"];
}

/// <summary>Nhà mình: ngủ nhờ, các bậc nhà từ lều, và các gian thêm được. Không có khóa này thì nhà là công trình có sẵn như cũ.</summary>
/// <param name="NguNho">Ngủ nhờ thì sáng dậy đầy tới phần này của sức.</param>
/// <param name="Bac">Theo thứ tự từ thấp lên; bậc đầu dựng bằng màn dựng nhà, các bậc sau lên từ bậc trước.</param>
/// <param name="Trong">Vùng là bên trong nhà, null nếu không có nhà nào vào được.</param>
/// <param name="Do">Đồ bày được trong nhà.</param>
public sealed record NhaMinh(double NguNho, IReadOnlyList<BacNha> Bac, IReadOnlyList<GianNha> Gian, string? Trong = null, IReadOnlyList<string>? Do = null);

/// <param name="Ngu">Ngủ dậy đầy tới phần này của sức.</param>
/// <param name="NguMua">Phần đó vào đêm mưa, null nếu nhà không dột.</param>
/// <param name="CanGian">Phải có chừng này gian mới lên được bậc này.</param>
public sealed record BacNha(string CongTrinh, double Ngu, double? NguMua = null, int CanGian = 0);

/// <param name="Sau">Gian phải dựng trước gian này.</param>
/// <param name="Khach">Chiều tối có chừng này hàng xóm đã quen qua ngồi chơi trước cửa.</param>
public sealed record GianNha(string Id, IReadOnlyDictionary<string, int> ChiPhi, int SoDem, string? Sau = null, int Khach = 0);

/// <summary>Bật phần "làng tự sống": giỏ hàng, lều, buổi giúp, chuyện trong ngày.</summary>
/// <param name="BanKinh">Đứng cách chỗ có chuyện chừng này ô thì coi như có mặt.</param>
/// <param name="DiemCoMat">Điểm thân mỗi người trong chuyện được thêm khi người chơi có mặt.</param>
/// <param name="ChoLayPhut">Quá giờ đi lấy chừng này phút trong game mà chưa lấy được thì coi như đã sang.</param>
/// <param name="GioKe">Từ giờ này, ra chỗ tụ họp thì được nghe kể chuyện trong ngày.</param>
public sealed record ChiSoLangSong(int BanKinh, int DiemCoMat, int ChoLayPhut, ClockTime GioKe);

/// <param name="Ra">Mỗi sáng giỏ có chừng này, không dồn quá một ngày.</param>
/// <param name="Can">Món cần lấy của người khác, trưa sang tận nơi.</param>
/// <param name="Them">Hôm trước có đủ món cần thì sáng được thêm chừng này.</param>
/// <param name="Ban">Người chơi mua một đơn vị trong giỏ hết mấy xu.</param>
/// <param name="Tra">Bán lại cho họ món đang cần, một đơn vị được mấy xu.</param>
/// <param name="GioLay">Từ giờ này mới sang nhà người khác lấy món mình cần. Mỗi người một giờ, để cả ngày đều có người qua lại.</param>
public sealed record GioHang(
    IReadOnlyDictionary<string, int> Ra, IReadOnlyDictionary<string, int> Can, IReadOnlyDictionary<string, int> Them,
    IReadOnlyDictionary<string, int> Ban, IReadOnlyDictionary<string, int> Tra, ClockTime? GioLay = null);

/// <param name="Viec">Những việc được tính, như <c>viec.tuoi</c> hay <c>cau_ca</c>.</param>
public sealed record BuoiGiup(IReadOnlyList<string> Viec, int So);

/// <param name="O">Ô trên trái của lều, lều rộng 3 ô sâu 2 ô.</param>
/// <param name="Nguoi">Ai ở lều này tới khi dọn vào làng.</param>
public sealed record LeuCoSan(Tile O, IReadOnlyList<string> Nguoi);

/// <param name="Viec">Những việc làm thì tay nghề này lên.</param>
/// <param name="Bac">Làm đủ chừng này lần thì lên bậc.</param>
/// <param name="Giam">Mỗi bậc làm nhanh và đỡ tốn sức hơn chừng này.</param>
public sealed record TayNghe(string Id, IReadOnlyList<string> Viec, IReadOnlyList<int> Bac, double Giam) : IDefinition;

/// <param name="Cho">Chuyện diễn ra cạnh chỗ của người này.</param>
public sealed record ChuyenNgay(string Id, IReadOnlyList<string> Nguoi, string Cho, ClockTime Tu, ClockTime Den, string? CongTrinh = null) : IDefinition;
