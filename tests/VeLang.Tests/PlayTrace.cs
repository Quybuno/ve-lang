using System.Globalization;
using VeLang.Core;

namespace VeLang.Tests;

/// <summary>
/// Mọi phím của một ván, để game chiếu lại y như thật. Mỗi dòng một chữ đầu: <c>b</c> đi mấy bước theo một hướng,
/// <c>l</c> một lệnh, <c>d</c> dừng đọc mấy giây, <c>n</c> đang định làm gì.
/// </summary>
/// <param name="title">Ai chơi, kiểu gì: dòng <c>t</c> đầu tệp.</param>
internal sealed class PlayTrace(string title)
{
    private readonly List<string> _lines = [$"t {title}"];
    private MoveInput _move;
    private int _steps;

    public void Step(MoveInput move)
    {
        if (move != _move) Flush();
        (_move, _steps) = (move, _steps + 1);
    }

    public void Command(ICommand command) => Add(command switch
    {
        SelectItem c => $"l SelectItem {c.ItemId}",
        SellGoods c => $"l SellGoods {c.ItemId} {c.Amount}",
        BuyItem c => $"l BuyItem {c.ItemId} {c.Amount}",
        BuyAnimal c => $"l BuyAnimal {c.AnimalId}",
        GiveRelic c => $"l GiveRelic {c.ItemId}",
        GiveGift c => $"l GiveGift {c.ItemId}",
        GiveToFestival c => $"l GiveToFestival {c.GiftId}",
        HelpRequest c => $"l HelpRequest {c.RequestId}",
        Cook c => $"l Cook {c.DishId}",
        NameAnimal c => $"l NameAnimal {c.AnimalId} {c.Name}",
        TakeTool c => $"l TakeTool {c.ToolId}",
        SetKeep c => $"l SetKeep {c.ItemId} {c.Amount}",
        PlaceBuilding c => $"l PlaceBuilding {c.DefId} {c.Origin.X} {c.Origin.Y}",
        Interact or PutDown or EatHeld or AcceptMeal or Core.Sleep => $"l {command.GetType().Name}",
        _ => throw new NotSupportedException(command.GetType().Name),
    });

    public void Pause(double seconds) => Add(string.Create(CultureInfo.InvariantCulture, $"d {seconds:0.00}"));

    public void Say(string what) => Add($"n {what}");

    public void Save(string path)
    {
        Flush();
        File.WriteAllLines(path, _lines);
    }

    private void Add(string line)
    {
        Flush();
        _lines.Add(line);
    }

    private void Flush()
    {
        if (_steps > 0) _lines.Add($"b {_move.Dx} {_move.Dy} {_steps}");
        _steps = 0;
    }
}
