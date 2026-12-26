namespace VeLang.Tests;

/// <summary>Một kiểu người chơi thử. Các mức yêu thích từ 0 tới 1.</summary>
/// <param name="Think">Đứng nghĩ mấy giây giữa hai việc.</param>
/// <param name="Detour">Quãng đường thật dài gấp mấy lần đường ngắn nhất.</param>
/// <param name="Listens">Phần lời thoại và mô tả thật sự đọc rồi nhớ. Người đọc lướt thì bỏ qua gần hết.</param>
/// <param name="BedHour">Tới giờ này thì về ngủ dù còn việc.</param>
/// <param name="Patience">Bí được mấy giây trong một ngày thì bỏ đi ngủ.</param>
/// <param name="Farm">Thích việc ruộng, chuồng.</param>
/// <param name="Build">Thích gom hàng, dựng nhà.</param>
/// <param name="Explore">Thích bấm thử thứ lạ, dọn nền hoang.</param>
/// <param name="Tidy">Thấy hàng rơi là gom về kho.</param>
/// <param name="Stroll">Thích đi dạo, ngồi chơi.</param>
/// <param name="Social">Hay bắt chuyện.</param>
/// <param name="Forget">Tỉ lệ ngày quên tưới.</param>
internal sealed record Persona(
    string Name, string Kind, double Think, double Detour, double Listens, int BedHour, double Patience,
    double Farm, double Build, double Explore, double Tidy, double Stroll, double Social, double Forget)
{
    /// <summary>Hai mươi người, trùng tên với hai mươi bạn chơi máy trong làng.</summary>
    public static readonly Persona[] Twenty =
    [
        new("An", "đọc kỹ, làm đều tay", 3, 1.6, 0.9, 21, 90, 0.6, 0.6, 0.5, 0.8, 0.1, 0.8, 0.0),
        new("Bình", "thích xây", 2.5, 1.5, 0.7, 22, 80, 0.3, 1.0, 0.4, 0.6, 0.0, 0.4, 0.2),
        new("Cúc", "thích trồng trọt", 3, 1.6, 0.7, 21, 90, 1.0, 0.3, 0.3, 0.6, 0.1, 0.5, 0.0),
        new("Dũng", "vội, bỏ qua lời thoại", 1, 1.3, 0.1, 23, 40, 0.4, 0.9, 0.4, 0.4, 0.0, 0.1, 0.3),
        new("Đào", "thích trò chuyện", 4, 1.8, 0.95, 20, 100, 0.5, 0.4, 0.5, 0.5, 0.3, 1.0, 0.1),
        new("Giang", "tò mò, thử mọi thứ", 2, 1.8, 0.5, 22, 80, 0.3, 0.4, 1.0, 0.3, 0.2, 0.6, 0.3),
        new("Hạnh", "chơi chậm, hay quên", 6, 2.0, 0.5, 20, 100, 0.5, 0.4, 0.3, 0.4, 0.3, 0.5, 0.4),
        new("Hùng", "người mới, không đọc gì", 4, 2.0, 0.05, 21, 50, 0.4, 0.5, 0.5, 0.3, 0.2, 0.1, 0.4),
        new("Khoa", "tính toán, tối ưu", 1.5, 1.2, 0.95, 24, 60, 0.7, 0.9, 0.6, 0.9, 0.0, 0.5, 0.0),
        new("Lan", "chỉ thích đi dạo", 5, 1.9, 0.5, 20, 120, 0.2, 0.2, 0.5, 0.2, 1.0, 0.7, 0.5),
        new("Lộc", "chơi buổi ngắn, ngủ sớm", 2, 1.5, 0.6, 16, 50, 0.5, 0.6, 0.4, 0.5, 0.0, 0.4, 0.1),
        new("Mận", "thích nuôi gà", 3, 1.6, 0.8, 21, 90, 0.9, 0.5, 0.3, 0.6, 0.1, 0.6, 0.0),
        new("Nam", "nóng nảy, bí là nghỉ", 1.5, 1.4, 0.3, 22, 25, 0.4, 0.7, 0.4, 0.3, 0.0, 0.2, 0.3),
        new("Ngân", "ngăn nắp, dọn sạch kho bãi", 3, 1.5, 0.8, 21, 90, 0.5, 0.5, 0.4, 1.0, 0.0, 0.5, 0.0),
        new("Oanh", "lớn tuổi, ít chơi game", 8, 2.2, 0.8, 20, 150, 0.6, 0.3, 0.2, 0.5, 0.2, 0.8, 0.1),
        new("Phúc", "trẻ em, thích bấm lung tung", 2, 2.3, 0.1, 21, 70, 0.3, 0.3, 1.0, 0.1, 0.6, 0.6, 0.6),
        new("Quân", "thức khuya, làm liền tay", 1, 1.3, 0.6, 24, 70, 0.7, 0.8, 0.5, 0.7, 0.0, 0.3, 0.1),
        new("Sơn", "chỉ thích dọn nền hoang", 2.5, 1.6, 0.6, 22, 80, 0.2, 0.3, 1.0, 0.4, 0.1, 0.5, 0.4),
        new("Thảo", "vừa chơi vừa làm việc khác", 7, 1.7, 0.4, 21, 80, 0.5, 0.5, 0.3, 0.5, 0.2, 0.3, 0.3),
        new("Tú", "quen game nông trại", 1.5, 1.3, 0.4, 24, 70, 0.9, 0.7, 0.6, 0.8, 0.0, 0.4, 0.0),
    ];
}
