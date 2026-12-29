using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Tới gần một dấu lạ, hoặc mảnh giấy nhắn ở cửa nhà trống, thì hiện một câu gợi. Mỗi dấu một lần một ngày để không nhắc đi nhắc lại;
/// muốn đọc lại thì đứng đó bấm E.
/// </summary>
public sealed class SignWatch(GameData data, DisplayData display, ISimulation sim, Hud hud)
{
    private const float SignTiles = 2.5f, LetterTiles = 1.6f;

    /// <summary>Chừng này bước mới nhìn quanh một lần.</summary>
    private const int Every = 15;

    private readonly HashSet<string> _shownToday = [];
    private int _day = -1;

    /// <summary>Đọc lại câu của dấu gần nhất trong tầm.</summary>
    /// <returns>Sai nếu quanh đây không có gì lạ.</returns>
    public bool ReadAgain()
    {
        if (Near() is not var (_, text, row)) return false;
        hud.ShowSign(text, row);
        return true;
    }

    public void OnStepped()
    {
        if (sim.State.BuocTrongNgay % Every != 0) return;
        if (_day != sim.State.Ngay)
        {
            _day = sim.State.Ngay;
            _shownToday.Clear();
        }
        if (Near() is var (key, text, row) && _shownToday.Add(key)) hud.ShowSign(text, row);
    }

    /// <summary>Hàng là hàng ô của hình; giấy cài trên cánh cửa, tức ngay trên ô cửa.</summary>
    private (string Key, string Text, int Row)? Near()
    {
        Vector2 feet = new((float)sim.State.NguoiChoi.X, (float)sim.State.NguoiChoi.Y);
        float Away(Tile t) => feet.DistanceTo(new Vector2(t.X + 0.5f, t.Y + 0.5f));

        foreach (TrangThaiCongTrinh house in sim.Region.CongTrinh)
            if (data.CongTrinh[house.Loai] is { Nguoi: not null, Cua: not null } def && Away(def.DoorAt(house.O)) <= LetterTiles && sim.LetterAt(house.Id) is { } letter)
                return ($"nha.{house.Id}", display.LetterText(letter), def.DoorAt(house.O).Y - 1);
        return sim.Signs.Where(s => s.Active && !s.Explained && Away(s.Tile) <= SignTiles).OrderBy(s => Away(s.Tile)).FirstOrDefault() is { } sign
            ? (sign.ThreadId, display.Chu[$"dau.{sign.ThreadId}"], sign.Tile.Y) : null;
    }
}
