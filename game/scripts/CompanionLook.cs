using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Dáng người của người chơi máy: lấy hình người chơi hoặc cô Mây (đội nón) rồi thay màu áo, màu tóc theo <c>mau_tam.json</c>,
/// đúng bảng màu ở mục 6.3 của ART_UI_SPEC.md. Nhờ vậy hai mươi người khác nhau mà không phải vẽ thêm hình nào.
/// </summary>
public static class CompanionLook
{
    private const string Bareheaded = PlayerLook.Plain, WithHat = "co_may";

    /// <summary>Khóa màu áo trong <c>mau_tam.json</c>, cũng là tên hình trong <see cref="Pictures"/>.</summary>
    public static string Key(string id) => $"ban_choi.{id}";

    /// <summary>Chưa chào lần nào thì chưa biết tên.</summary>
    public static string Name(DisplayData display, ISimulation sim, string id) => display.Chu[sim.Familiarity(id) > 0 ? Key(id) : "hang_xom.nguoi_moi"];

    public static void AddTo(Pictures pictures, GameData data, DisplayData display)
    {
        foreach (string id in data.BanChoi.Nguoi.Select(n => n.Id))
        {
            string original = display.MauTam.ContainsKey($"{Key(id)}.non") ? WithHat : Bareheaded;
            Dictionary<uint, Color> colors = [];
            Recoloring.AddShades(colors, original == WithHat ? Recoloring.HattedShirt : Recoloring.PlayerShirt, new Color(display.MauTam[Key(id)]), main: 1);
            // Áo có màu đen trùng màu tóc thì không đổi, nên người đội nón để tóc đen.
            if (original == Bareheaded) Recoloring.AddShades(colors, Recoloring.Hair, new Color(display.MauTam[$"{Key(id)}.toc"]), main: 0);
            pictures.AddRecoloredPerson(Key(id), original, colors);
        }
    }
}
