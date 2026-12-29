using System;
using System.Globalization;
using System.IO;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Chiếu lại một ván của máy chơi thử, để xem họ chơi thế nào. Ván do <c>PersonaTests</c> ghi ra khi có biến môi trường
/// <c>GHI_VAN</c>; mỗi dòng của tệp xem ở <c>PlayTrace</c>. Bật bằng <c>-- --chieu-lai=đường/dẫn --nhanh=20</c>.
/// </summary>
public sealed class Replay
{
    private readonly string[] _lines;
    private readonly int _speed;
    private readonly DisplayData _display;
    private readonly Label _label = new();
    private int _next;

    // Dòng đang chiếu dở: còn mấy bước, và đi hướng nào. Hướng null là đang dừng để đọc.
    private int _left;
    private MoveInput? _move;
    private string _who = "";

    private Replay(string path, int speed, DisplayData display, Node hud)
    {
        (_lines, _speed, _display) = (File.ReadAllLines(path), speed, display);
        _label.AddThemeFontSizeOverride("font_size", 40);
        _label.AddThemeConstantOverride("outline_size", 12);
        _label.AddThemeColorOverride("font_outline_color", new Color("#2B1E15"));
        _label.Position = new Vector2(28, 116);
        hud.AddChild(_label);
    }

    /// <summary>Game được mở để chiếu lại một ván.</summary>
    public static bool Requested => System.Linq.Enumerable.Any(OS.GetCmdlineUserArgs(), a => a.StartsWith("--chieu-lai="));

    public static Replay? FromCommandLine(DisplayData display, Node hud) =>
        Argument("--chieu-lai=") is { } path ? new Replay(path, int.Parse(Argument("--nhanh=") ?? "1", CultureInfo.InvariantCulture), display, hud) : null;

    /// <summary>Chạy phần của một bước hình.</summary>
    /// <returns>Sai khi hết ván.</returns>
    public bool Advance(GameData data, Func<ICommand, Result> execute, Action<MoveInput> step)
    {
        for (int i = 0; i < _speed; i++)
        {
            while (_left == 0)
            {
                if (_next == _lines.Length) return false;
                Read(_lines[_next++].Split(' '), data, execute);
            }
            _left--;
            if (_move is { } move) step(move);
        }
        return true;
    }

    private void Read(string[] line, GameData data, Func<ICommand, Result> execute)
    {
        string rest = string.Join(' ', line[1..]);
        switch (line[0])
        {
            case "t": _who = rest; break;
            case "n": _label.Text = _display.Text("chieu_lai.nhan", ("ten", _who), ("viec", rest), ("lan", _speed)); break;
            case "b": (_move, _left) = (new MoveInput(Number(line[1]), Number(line[2])), Number(line[3])); break;
            case "d": (_move, _left) = (null, (int)(double.Parse(line[1], CultureInfo.InvariantCulture) * data.CanBang.BuocMoiGiay)); break;
            case "l": execute(Command(line)); break;
        }
    }

    private static ICommand Command(string[] line) => line[1] switch
    {
        nameof(Interact) => new Interact(),
        nameof(PutDown) => new PutDown(),
        nameof(Sleep) => new Sleep(),
        nameof(SelectItem) => new SelectItem(line[2]),
        nameof(GiveRelic) => new GiveRelic(line[2]),
        nameof(GiveGift) => new GiveGift(line[2]),
        nameof(GiveToFestival) => new GiveToFestival(line[2]),
        nameof(HelpRequest) => new HelpRequest(line[2]),
        nameof(Cook) => new Cook(line[2]),
        nameof(EatHeld) => new EatHeld(),
        nameof(AcceptMeal) => new AcceptMeal(),
        nameof(NameAnimal) => new NameAnimal(Number(line[2]), string.Join(' ', line[3..])),
        nameof(TakeTool) => new TakeTool(line[2]),
        nameof(BuyAnimal) => new BuyAnimal(line[2]),
        nameof(BuyItem) => new BuyItem(line[2], Number(line[3])),
        nameof(SellGoods) => new SellGoods(line[2], Number(line[3])),
        nameof(SetKeep) => new SetKeep(line[2], Number(line[3])),
        nameof(PlaceBuilding) => new PlaceBuilding(line[2], new Tile(Number(line[3]), Number(line[4]))),
        _ => throw new FormatException($"Lệnh lạ trong ván ghi lại: {line[1]}."),
    };

    private static int Number(string text) => int.Parse(text, CultureInfo.InvariantCulture);

    private static string? Argument(string name) => Array.Find(OS.GetCmdlineUserArgs(), a => a.StartsWith(name, StringComparison.Ordinal))?[name.Length..];
}
