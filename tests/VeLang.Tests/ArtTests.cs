using System.Buffers.Binary;
using VeLang.Data;

namespace VeLang.Tests;

/// <summary>
/// Hình trong <c>game/art</c> đúng tên và đúng kích thước ở ART_UI_SPEC.md. Phải soát ở đây, vì sai tên thì game không báo gì,
/// chỉ vẽ ô màu.
/// </summary>
public class ArtTests
{
    private const int TilePx = 16;

    private static readonly GameData Data = GameData.Load(RealData.Files());
    private static readonly DisplayData Display = DisplayData.Load(RealData.Files(), Data);

    private static readonly GameData Together = GameData.Load(RealData.TogetherFiles());
    private static readonly PhoCho Town = Together.PhoCho!;

    /// <summary>Việc nào làm bằng tay thì được có hình công cụ.</summary>
    private static readonly HashSet<string> Actions =
        [.. Data.CanBang.GiayLam.Keys, .. RuleIds.SideWork, RuleIds.DungNha, .. Data.DanLang.Values.SelectMany(d => d.ViecVat ?? []).Select(c => c.Dang),
            .. Data.NgayHoi.Values.SelectMany(f => f.Buoi).SelectMany(part => (part.Rieng?.Values ?? []).Append(part.Dang)).OfType<string>(),
            .. Town.Nguoi.Select(p => p.Dang).OfType<string>()];

    /// <summary>Đồ bày và đồ cầm trên tay trong các ngày hội.</summary>
    private static readonly HashSet<string> Festive = [.. Data.NgayHoi.Values.SelectMany(f => f.Bay.Select(d => d.Hinh).Concat(f.Buoi.Select(part => part.Cam).OfType<string>()))];

    [Fact]
    public void Everything_shown_at_a_festival_has_a_picture() =>
        Assert.All(Festive, name => Assert.True(File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", $"hoi.{name}.png")), name));

    [Fact]
    public void Every_mood_has_a_picture() =>
        Assert.All(Data.CanBang.TamTrang!, mood => Assert.True(File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", $"tam_trang.{mood.Id}.png")), mood.Id));

    [Fact]
    public void Every_region_has_a_sign() =>
        Assert.All(Data.BanDo.Values, map => Assert.True(File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", $"bien_ten.{map.VungId}.png")), map.VungId));

    /// <summary>Mọi dáng vẻ người chơi chọn được. Màu tóc, màu áo thì game tự đổi.</summary>
    private static readonly HashSet<string> Looks =
        [.. from hair in Data.DangNguoi.KieuToc from face in Data.DangNguoi.GuongMat from hat in (string[])["", ".non"] select $"nguoi_choi.{hair}.{face}{hat}"];

    [Fact]
    public void Every_look_the_player_can_choose_has_a_picture() =>
        Assert.All(Looks, name => Assert.True(File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", name + ".png")), name));

    [Fact]
    public void Everyone_has_a_walk() =>
        Assert.All(Data.DanLang.Keys.Concat(Looks), name => Assert.True(File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", name + ".di.png")), name));

    [Fact]
    public void Every_picture_has_a_known_name_and_the_right_size()
    {
        string folder = Path.Combine(RealData.RepoFolder, "game", "art");
        if (!Directory.Exists(folder)) return; // chưa có hình nào thì game vẽ ô màu hết
        Assert.Empty(Directory.EnumerateFiles(folder, "*.png", SearchOption.AllDirectories).Select(file =>
        {
            (int width, int height) = SizeOf(file);
            return Problem(Path.GetRelativePath(folder, file).Replace('\\', '/')[..^".png".Length], width, height);
        }).OfType<string>());
    }

    [Theory]
    [InlineData("co", 16, 16)]
    [InlineData("duong_dat", 64, 64)]
    [InlineData("cay_go", 32, 48)]
    [InlineData("nha_tranh.xong", 80, 64)]
    [InlineData("nha_tranh.nen", 64, 48)]
    [InlineData("cong_lang.xong", 64, 48)]
    [InlineData("nguoi_choi", 96, 128)]
    [InlineData("chu_kha", 24, 32)]
    [InlineData("ga", 16, 16)]
    [InlineData("xe_trau", 32, 24)]
    [InlineData("xe_day", 18, 11)]
    [InlineData("muong_nuoc.xong", 256, 16)]
    [InlineData("ao_ca.xong", 64, 48)]
    [InlineData("co", 48, 16)]
    [InlineData("ruong_uot", 16, 16)]
    [InlineData("ruong_rao", 64, 64)]
    [InlineData("tam_trang.vui", 16, 16)]
    [InlineData("dau.con_do", 48, 24)]
    [InlineData("cay_da", 96, 96)]
    [InlineData("luy_tre", 32, 48)]
    [InlineData("co_tranh", 16, 24)]
    [InlineData("mon.go", 16, 16)]
    [InlineData("mon.go", 64, 16)]
    [InlineData("mon.gach_hoa", 16, 16)]
    [InlineData("lop.mai_sap", 32, 16)]
    [InlineData("ngo", 80, 32)]
    [InlineData("thuyen", 80, 48)]
    [InlineData("dang.tuoi", 48, 96)]
    [InlineData("dang.quet_san", 48, 96)]
    [InlineData("can_cau", 24, 192)]
    [InlineData("ghe", 10, 5)]
    [InlineData("khoi_bep", 64, 24)]
    [InlineData("cay_go.2", 48, 58)]
    [InlineData("cay_go.2.xuan", 48, 58)]
    [InlineData("canh.lau", 22, 32)]
    [InlineData("bien_ten.bai_song", 208, 72)]
    [InlineData("khoe.ca_chep", 48, 32)]
    public void Right_picture_passes(string name, int width, int height) => Assert.Null(Problem(name, width, height));

    [Theory]
    [InlineData("co", 32, 32)]
    [InlineData("nha_tranh", 80, 64)]
    [InlineData("nha_tranh.mai", 80, 64)]
    [InlineData("nha_tranh.xong", 82, 64)]
    [InlineData("nha_tranh.xong", 80, 65)]
    [InlineData("nha_tranh.xong", 62, 48)]
    [InlineData("nha_tranh.xong", 79, 64)]
    [InlineData("nha_tranh.xong", 80, 80)]
    [InlineData("cong_lang.xong", 64, 49)]
    [InlineData("nguoi_choi", 48, 64)]
    [InlineData("nguoi_choi", 32, 32)]
    [InlineData("cay_thong", 16, 16)]
    [InlineData("nguoi/ba_to", 24, 32)]
    [InlineData("co", 24, 16)]
    [InlineData("duong_dat", 32, 48)]
    [InlineData("cay_da", 128, 96)]
    [InlineData("cay_da", 47, 48)]
    [InlineData("co_tranh", 64, 64)]
    [InlineData("mon.go", 32, 16)]
    [InlineData("mon.go", 16, 24)]
    [InlineData("mon.vang", 16, 16)]
    [InlineData("lop.mai_sap", 16, 32)]
    [InlineData("lop.mai", 16, 16)]
    [InlineData("ngo", 16, 32)]
    [InlineData("ngo", 96, 32)]
    [InlineData("ngo", 80, 40)]
    [InlineData("thuyen", 96, 48)]
    [InlineData("dang.tuoi", 48, 72)]
    [InlineData("dang.nhay_mua", 48, 96)]
    [InlineData("can_cau", 24, 48)]
    [InlineData("khoi_bep", 16, 24)]
    [InlineData("gieng.xong", 256, 16)]
    [InlineData("khoi_bep", 64, 32)]
    [InlineData("cay_go.2", 64, 58)]
    [InlineData("nha_tranh.2", 80, 64)]
    [InlineData("canh.thong", 16, 16)]
    [InlineData("canh.lau", 48, 32)]
    [InlineData("bien_ten.bai_song", 192, 64)]
    [InlineData("bien_ten.rung_thong", 208, 72)]
    [InlineData("khoe.ca_chep", 32, 32)]
    [InlineData("khoe.ca_map", 48, 32)]
    public void Wrong_picture_is_reported(string name, int width, int height) => Assert.NotNull(Problem(name, width, height));

    /// <summary>Null là hình dùng được. Tên phải là khóa mà phần hình có tìm tới.</summary>
    private static string? Problem(string name, int width, int height)
    {
        string? rule = Rule(name, width, height);
        return rule == null ? null : $"{name}.png ({width} × {height}): {rule}";
    }

    private static string? Rule(string name, int width, int height)
    {
        // Hình riêng của một mùa, rồi dáng thứ mấy của một thứ mọc hoang: cùng luật với hình gốc.
        if (Data.ThoiTiet.CacMua.FirstOrDefault(s => name.EndsWith($".{s}")) is { } season) name = name[..^(season.Length + 1)];
        if (name.Split('.') is [var wild, [>= '2' and <= '9']] && Data.TaiNguyen.ContainsKey(wild)) name = wild;
        if (name.StartsWith("thu.")) return !Data.ThuRung.ContainsKey(name["thu.".Length..]) ? "không có loài thú nào tên này" : (width, height) == (3 * TilePx, TilePx) ? null : "ba hình 16 × 16: cúi ăn, ngẩng đầu, chạy";
        if (name.StartsWith("vet.")) return !Data.ThuRung.ContainsKey(name["vet.".Length..]) ? "không có loài thú nào tên này" : (width, height) == (TilePx, TilePx) ? null : "16 × 16";
        if (name == "bay") return (width, height) == (2 * TilePx, TilePx) ? null : "hai hình 16 × 16: đang giương và đã sập";
        if (name.StartsWith("canh."))
            return !Display.CanhVat.Any(c => $"canh.{c.Id}" == name) ? "không có cảnh vật nào tên này" : IsStrip() || width % 2 == 0 && width <= 32 && height <= 32 ? null : "cảnh vật nằm sát đất 16 × 16, hoặc đứng không quá 32 × 32";
        bool IsStrip() => height == TilePx && width % TilePx == 0 && width <= 4 * TilePx;
        bool flat = IsStrip();
        if (Data.ODat.TryGetValue(name, out ODat? soil))
        {
            if (flat || (width, height) is (4 * TilePx, 4 * TilePx)) return null;
            if (soil.Di) return "phải là 1 tới 4 ô 16 × 16 xếp hàng ngang, hoặc bộ ghép nền 64 × 64";
            return width % 2 == 0 && width <= 7 * TilePx && height > TilePx && height <= 7 * TilePx ? null : "hình đứng có bề ngang chẵn, không quá 112 × 112";
        }
        if (name == "ruong_rao") return (width, height) is (4 * TilePx, 4 * TilePx) ? null : "phải là bộ ghép 64 × 64 xếp như ruong_nuoc";
        if (name == "ruong_uot" || name.StartsWith("lop.") && Data.NenHoang.Values.Any(r => r.Lop.Any(l => $"lop.{l.Id}" == name)))
            return flat ? null : "phải là 1 tới 4 ô 16 × 16 xếp hàng ngang";
        if (Data.TaiNguyen.TryGetValue(name, out TaiNguyen? bush) && bush.Di)
            return flat || width % 2 == 0 && width <= 24 && height <= 2 * TilePx ? null : "phải là 1 tới 4 ô 16 × 16 xếp hàng ngang, hoặc bụi đứng không quá 24 × 32";
        if (name.StartsWith("mon.") && Data.Mon.ContainsKey(name["mon.".Length..]))
            return height == TilePx && (width == TilePx || width == Data.CanBang.BacDong.Count * TilePx) ? null : "món hàng 16 × 16, xếp 1 hình, hoặc mỗi mức của đống một hình";
        if (name.StartsWith("khoe."))
        {
            if (Data.Ca.FirstOrDefault(c => $"khoe.{c.Mon}" == name) is not { } fish) return "không có loài cá nào tên này";
            (int w, int h) = fish.Cu != null ? (64, 40) : (3 * TilePx, 2 * TilePx);   // cá bí mật vẽ to hơn
            return (width, height) == (w, h) ? null : $"hình khoe cá {w} × {h}";
        }
        if (Together.Cay.TryGetValue(name, out Cay? crop))
            return width % TilePx == 0 && width >= 2 * TilePx && width <= (crop.SoDemChin + 1) * TilePx && height >= TilePx && height <= 2 * TilePx
                ? null : $"mỗi hình rộng 16, cao tới 32, xếp từ 2 tới {crop.SoDemChin + 1} hình từ mới gieo tới chín";
        if (name.StartsWith("dang."))
            return !Actions.Contains(name["dang.".Length..]) ? "không có việc nào tên này" : (width, height) == (48, 96) ? null : "công cụ 24 × 24, hai cột giơ lên và bổ xuống, bốn hàng như hình người";
        if (name == "can_cau") return (width, height) == (24, 192) ? null : "cần câu 24 × 48, bốn hàng như hình người";
        if (name == "phao") return (width, height) == (12, 6) ? null : "phao 6 × 6, hai hình: nổi và chìm";
        if (name == "bien_go") return (width, height) == (24, 22) ? null : "biển gỗ 24 × 22: mép 4, giữa 16, mép 4";
        if (name == "ke_ky_vat") return (width, height) == (44, 38) ? null : "44 × 38, bốn cột ba tầng như StandingView.DrawShelf";
        if (name == "bang_loi_nho") return (width, height) == (24, 28) ? null : "24 × 28, mặt bảng khớp chỗ dán giấy trong StandingView.AddRequestBoard";
        if (name == "giay_nhan") return (width, height) == (8, 8) ? null : "8 × 8, cài vừa cánh cửa";
        if (name.StartsWith("dau."))
            return !Together.MachChuyen.Values.Any(m => m.Dau != null && $"dau.{m.Id}" == name) && !Together.BanDo.Values.SelectMany(m => m.Dau).Any(d => $"dau.{d.Ten}" == name) ? "không có mạch chuyện nào có dấu lạ tên này"
                : width % 2 == 0 && width <= 3 * TilePx && height <= 2 * TilePx ? null : "dấu lạ bề ngang chẵn, không quá 48 × 32";
        if (name == "leu_dam") return (width, height) == (3 * TilePx, 40) ? null : "48 × 40, lều ba ô, mái đua lên 8 px";
        if (name is "gio_hang" or "gio_hang_rong") return (width, height) == (TilePx, TilePx) ? null : "16 × 16";
        if (name == "the_cong") return (width, height) == (8, 12) ? null : "8 × 12, đỉnh ảnh là đầu dây";
        if (name == "manh_giay") return (width, height) == (6, 7) ? null : "6 × 7";
        if (name.StartsWith("tam_trang."))
            return Data.CanBang.TamTrang?.Any(m => $"tam_trang.{m.Id}" == name) != true ? "không có tâm trạng nào tên này" : (width, height) == (TilePx, TilePx) ? null : "16 × 16";
        if (name.StartsWith("bien_ten."))
            return Together.BanDo.Values.All(m => $"bien_ten.{m.VungId}" != name) ? "không có vùng nào tên này" : (width, height) == (208, 72) ? null : "208 × 72, mặt chữ như RegionSign.Face";
        if (name.StartsWith("mon_an.")) return !Data.MonAn.ContainsKey(name["mon_an.".Length..]) ? "không có món ăn nào tên này" : (width, height) == (TilePx, TilePx) ? null : "16 × 16";
        if (name == "bat_com") return (width, height) == (5 * TilePx, TilePx) ? null : "năm bát 16 × 16 từ hết tới đầy";
        if (name.StartsWith("ky_vat.")) return (width, height) == (8, 8) ? null : "8 × 8, vừa một ngăn kệ";
        if (name is "chau_hoa" or "ghe") return width <= 16 && height <= 16 && width % 2 == 0 ? null : "đồ nhỏ, bề ngang chẵn, không quá 16 × 16";
        if (name == "khoi_bep") return width % TilePx == 0 && width >= 2 * TilePx && width <= 8 * TilePx && height == 24 ? null : "khói bếp xếp 2 tới 8 hình 16 × 24";
        if (name == "thuyen") return width == 5 * TilePx && height >= 2 * TilePx && height <= 4 * TilePx ? null : "thuyền rộng 80, cao 32 tới 64";
        if (name is "sap_vang" or "sap_vang_rong") return (width, height) == (2 * TilePx, 24) ? null : "32 × 24";
        if (name.Split('.') is ["mat", var seller, "vui" or "nghi" or "doi"])
            return !Town.Nguoi.Any(p => p.Id == seller) ? "không có người bán nào tên này" : (width, height) == (4 * TilePx, 4 * TilePx) ? null : "64 × 64";
        if (name == "ban_do_giay") return (width, height) == (640, 400) ? null : "tờ bản đồ 640 × 400";
        if (name.StartsWith("ban_do_giay."))
            return GameData.Load(RealData.TogetherFiles()).BanDo.Values.All(m => $"ban_do_giay.{m.VungId}" != name) ? "không có vùng nào tên này" : (width, height) == (144, 96) ? null : "144 × 96";
        bool InTown(string id) => Town.Nguoi.Any(p => p.Id == id);
        if (InTown(name) || name.EndsWith(".di") && InTown(name[..^".di".Length]))
            return (width, height) == (name.EndsWith(".di") ? (192, 128) : (96, 128)) ? null : "người ở phố: tờ đứng 96 × 128, tờ đi 192 × 128";
        if (name.EndsWith(".di") && name[..^".di".Length] is var walker && (Data.DanLang.ContainsKey(walker) || walker == "nguoi_choi" || Looks.Contains(walker)))
            return (width, height) == (192, 128) ? null : "dáng đi đủ 8 cột, 4 hàng khung 24 × 32";
        if (name.EndsWith(".ganh") && Data.DanLang.ContainsKey(name[..^".ganh".Length]))
            return (width, height) == (192, 128) ? null : "dáng mang hàng đủ 8 cột, 4 hàng khung 24 × 32";
        if (name.Split(".lam.") is [var crafter, var action] && Data.DanLang.ContainsKey(crafter))
            return !File.Exists(Path.Combine(RealData.RepoFolder, "game", "art", $"dang.{action}.png")) ? "không có việc nào tên này"
                : (width, height) == (48, 128) ? null : "dáng làm nghề 2 cột, 4 hàng khung 24 × 32";
        if (Data.DanLang.ContainsKey(name) || name == "nguoi_choi")
            return width is 24 or 96 && height is 32 or 128 ? null : "mỗi hình người 24 × 32, xếp 1 hoặc 4 cột, 1 hoặc 4 hàng";
        if (Looks.Contains(name)) return (width, height) == (96, 128) ? null : "dáng người chơi đủ 4 cột, 4 hàng khung 24 × 32";
        if (name.StartsWith("hoi."))
            return !Festive.Contains(name["hoi.".Length..]) ? "không ngày hội nào bày hay cầm thứ này" : width % 2 == 0 && width <= 3 * TilePx && height <= 5 * TilePx ? null : "đồ ngày hội có bề ngang chẵn, không quá 48 × 80";
        if (width % 2 != 0) return "bề ngang phải chẵn, để gốc hình rơi đúng giữa";
        if (name.StartsWith("gian."))
            return Data.CanBang.NhaMinh?.Gian.Any(g => $"gian.{g.Id}" == name) != true ? "không có gian nào tên này" : (width, height) == (80, 64) ? null : "phần thêm của gian vẽ chồng lên nhà, 80 × 64";
        if (name.Split('.') is [var id, var stage] && Data.CongTrinh.TryGetValue(id, out CongTrinh? building) && building.Hinh.Contains(stage))
        {
            int ground = building.KichThuoc.Cols * TilePx, depth = building.KichThuoc.Rows * TilePx;
            if ((building.DanNuoc != null || building.DiNhanh > 1) && (width, height) == (16 * TilePx, TilePx)) return null;   // hình ghép theo các cạnh có nối
            int roof = building.CotDiQua == null ? TilePx : 2 * TilePx;   // cổng phải cao cho người đi lọt
            return width >= ground && width <= ground + 16 && height >= depth && height <= depth + roof
                ? null : $"nền {ground} × {depth}, mái được đua ra tối đa 8 px mỗi bên và {roof} px phía trên";
        }
        if (Data.TaiNguyen.ContainsKey(name)) return width <= 3 * TilePx && height <= 4 * TilePx ? null : "cây không quá 48 × 64";
        if (Data.VatNuoi.ContainsKey(name) || name.EndsWith("_con") && Data.VatNuoi.ContainsKey(name[..^"_con".Length]) || name is "xe_trau" or "xe_day") return width <= 32 && height <= 24 ? null : "vật nuôi không quá 32 × 24";
        return "game không tìm hình nào tên này";
    }

    /// <summary>Kích thước ghi ngay đầu tệp PNG.</summary>
    private static (int Width, int Height) SizeOf(string file)
    {
        byte[] head = new byte[24];
        using FileStream png = File.OpenRead(file);
        png.ReadExactly(head);
        Assert.True(head.AsSpan(0, 8).SequenceEqual<byte>([0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10]), $"{file} không phải PNG.");
        return (BinaryPrimitives.ReadInt32BigEndian(head.AsSpan(16)), BinaryPrimitives.ReadInt32BigEndian(head.AsSpan(20)));
    }
}
