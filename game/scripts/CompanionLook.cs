using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Dáng người của người chơi máy: lấy hình người chơi hoặc cô Mây (đội nón) rồi thay màu áo, màu tóc theo <c>mau_tam.json</c>,
/// đúng bảng màu ở mục 6.3 của ART_UI_SPEC.md. Nhờ vậy hai mươi người khác nhau mà không phải vẽ thêm hình nào.
/// </summary>
public static class CompanionLook
{
    private const string Bareheaded = "nguoi_choi", WithHat = "co_may";
    private const float Darker = 0.28f, Lighter = 0.22f;

    // Áo trong hai hình gốc: tối, chính, sáng. Tóc: tối, vừa, sáng.
    private static readonly Dictionary<string, string[]> Shirts = new()
    {
        [Bareheaded] = ["#2D4167", "#3F5A8C"],
        [WithHat] = ["#356541", "#4A8A58", "#6BA877"],
    };
    private static readonly string[] Hair = ["#2C222F", "#3B2F42", "#51465C"];

    /// <summary>Khóa màu áo trong <c>mau_tam.json</c>, cũng là tên hình trong <see cref="Pictures"/>.</summary>
    public static string Key(string id) => $"ban_choi.{id}";

    public static void AddTo(Pictures pictures, GameData data, DisplayData display)
    {
        foreach (string id in data.BanChoi.Nguoi.Select(n => n.Id))
        {
            string original = display.MauTam.ContainsKey($"{Key(id)}.non") ? WithHat : Bareheaded;
            Dictionary<uint, Color> colors = [];
            AddShades(colors, Shirts[original], new Color(display.MauTam[Key(id)]), main: 1);
            // Áo có màu đen trùng màu tóc thì không đổi, nên người đội nón để tóc đen.
            if (original == Bareheaded) AddShades(colors, Hair, new Color(display.MauTam[$"{Key(id)}.toc"]), main: 0);
            pictures.AddRecolored(Key(id), original, colors);
        }
    }

    /// <param name="main">Bậc nào của hình gốc nhận đúng màu mới; các bậc khác tối hoặc sáng dần từ đó.</param>
    private static void AddShades(Dictionary<uint, Color> colors, string[] shades, Color color, int main)
    {
        for (int i = 0; i < shades.Length; i++)
            colors[new Color(shades[i]).ToRgba32()] = i < main ? color.Darkened(Darker) : color.Lightened(Lighter * (i - main));
    }
}
