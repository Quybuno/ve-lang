using System.Collections.Generic;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Hình người chơi theo dáng vẻ đã chọn. Mỗi kiểu tóc, gương mặt, có nón hay không là một hình riêng do <c>tools/hinh/moc3.js</c> vẽ;
/// màu tóc và màu áo thì đổi màu ngay trong game.
/// </summary>
public static class PlayerLook
{
    /// <summary>Dáng của hình gốc: tóc buộc hai bên, mặt mềm mại.</summary>
    public const string Plain = "nguoi_choi.buoc_hai_ben.mem_mai";

    /// <summary>Từ giờ khóa <paramref name="key"/> là hình của dáng vẻ này.</summary>
    /// <summary>Hình cho người đi chợ: dùng lại hình người chơi, mỗi người một kiểu tóc, một màu áo.</summary>
    public static void ApplyMarketGoers(Pictures pictures, DisplayData display, DangNguoi options)
    {
        for (int i = 0; i < StandingView.MarketGoers; i++)
            Apply(pictures, display, new NhanVat("", options.GuongMat[i % options.GuongMat.Count], options.KieuToc[(i + 1) % options.KieuToc.Count],
                options.MauToc[i % options.MauToc.Count], options.MauAo[(i + 2) % options.MauAo.Count], DoiNon: true), StandingView.Goer + i);
    }

    public static void Apply(Pictures pictures, DisplayData display, NhanVat look, string key = StandingView.PlayerKey)
    {
        Dictionary<uint, Color> colors = [];
        Recoloring.AddShades(colors, Recoloring.PlayerShirt, new Color(display.MauTam[$"mau_ao.{look.MauAo}"]), main: 1);
        Recoloring.AddShades(colors, Recoloring.Hair, new Color(display.MauTam[$"mau_toc.{look.MauToc}"]), main: 0);
        pictures.AddRecoloredPerson(key, $"nguoi_choi.{look.KieuToc}.{look.GuongMat}{(look.DoiNon ? ".non" : "")}", colors);
    }
}

/// <summary>Đổi màu áo, màu tóc của các hình người, đúng bảng màu ở mục 6.3 của ART_UI_SPEC.md.</summary>
public static class Recoloring
{
    private const float Darker = 0.28f, Lighter = 0.22f;

    // Các bậc màu trong hình gốc. Áo: tối, chính, và sáng nếu có. Tóc: tối, vừa, sáng.
    public static readonly string[] PlayerShirt = ["#2D4167", "#3F5A8C"], HattedShirt = ["#356541", "#4A8A58", "#6BA877"], Hair = ["#2C222F", "#3B2F42", "#51465C"];

    /// <param name="main">Bậc nào của hình gốc nhận đúng màu mới; các bậc khác tối hoặc sáng dần từ đó. Đã đúng màu ấy rồi thì để nguyên cả dải.</param>
    public static void AddShades(Dictionary<uint, Color> colors, string[] shades, Color color, int main)
    {
        if (new Color(shades[main]).ToRgba32() == color.ToRgba32()) return;
        for (int i = 0; i < shades.Length; i++)
            colors[new Color(shades[i]).ToRgba32()] = i < main ? color.Darkened(Darker) : color.Lightened(Lighter * (i - main));
    }
}
