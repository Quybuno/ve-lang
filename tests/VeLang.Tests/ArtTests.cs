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
    [InlineData("nguoi_choi", 96, 128)]
    [InlineData("chu_kha", 24, 32)]
    [InlineData("ga", 16, 16)]
    [InlineData("xe_trau", 32, 24)]
    public void Right_picture_passes(string name, int width, int height) => Assert.Null(Problem(name, width, height));

    [Theory]
    [InlineData("co", 32, 32)]
    [InlineData("nha_tranh", 80, 64)]
    [InlineData("nha_tranh.mai", 80, 64)]
    [InlineData("nha_tranh.xong", 82, 64)]
    [InlineData("nha_tranh.xong", 80, 65)]
    [InlineData("nha_tranh.xong", 62, 48)]
    [InlineData("nha_tranh.xong", 79, 64)]
    [InlineData("nguoi_choi", 48, 64)]
    [InlineData("nguoi_choi", 32, 32)]
    [InlineData("cay_thong", 16, 16)]
    [InlineData("mon.go", 16, 16)]
    [InlineData("nguoi/ba_to", 24, 32)]
    public void Wrong_picture_is_reported(string name, int width, int height) => Assert.NotNull(Problem(name, width, height));

    /// <summary>Null là hình dùng được. Tên phải là khóa mà phần hình có tìm tới.</summary>
    private static string? Problem(string name, int width, int height)
    {
        string? rule = Rule(name, width, height);
        return rule == null ? null : $"{name}.png ({width} × {height}): {rule}";
    }

    private static string? Rule(string name, int width, int height)
    {
        if (Data.ODat.ContainsKey(name) || Data.TaiNguyen.TryGetValue(name, out TaiNguyen? flat) && flat.Di)
            return (width, height) is (TilePx, TilePx) || (width, height) is (4 * TilePx, 4 * TilePx) && Data.ODat.ContainsKey(name)
                ? null : "phải là một ô 16 × 16, hoặc bộ ghép nền 64 × 64";
        if (Data.DanLang.ContainsKey(name) || name == "nguoi_choi")
            return width is 24 or 96 && height is 32 or 128 ? null : "mỗi hình người 24 × 32, xếp 1 hoặc 4 cột, 1 hoặc 4 hàng";
        if (width % 2 != 0) return "bề ngang phải chẵn, để gốc hình rơi đúng giữa";
        if (name.Split('.') is [var id, var stage] && Data.CongTrinh.TryGetValue(id, out CongTrinh? building) && building.Hinh.Contains(stage))
        {
            int ground = building.KichThuoc.Cols * TilePx, depth = building.KichThuoc.Rows * TilePx;
            return width >= ground && width <= ground + 16 && height >= depth && height <= depth + 16
                ? null : $"nền {ground} × {depth}, mái được đua ra tối đa 8 px mỗi bên và 16 px phía trên";
        }
        if (Data.TaiNguyen.ContainsKey(name)) return width <= 3 * TilePx && height <= 4 * TilePx ? null : "cây không quá 48 × 64";
        if (Data.VatNuoi.ContainsKey(name) || name == "xe_trau") return width <= 32 && height <= 24 ? null : "vật nuôi không quá 32 × 24";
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
