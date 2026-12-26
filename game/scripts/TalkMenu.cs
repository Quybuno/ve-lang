using System;
using System.Collections.Generic;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Trò chuyện với một người: một câu, nút nghe câu kế, và nút đưa món đồ cũ người đó muốn xem. Người đó có công cụ muốn tặng thì tặng ngay lúc vừa chào. Lần sau lại gần thì nghe
/// tiếp câu chưa nghe, không lặp lại câu vừa rồi.
/// </summary>
public sealed class TalkMenu(GameData data, DisplayData display, ISimulation sim, ChoicePanel panel, Func<ICommand, Result> execute)
{
    /// <summary>Những câu mỗi người đã nói trong lượt này. Nói hết rồi thì quay lại từ đầu.</summary>
    private readonly Dictionary<string, HashSet<string>> _heard = [];
    private string _text = "";

    public void Open(Conversation talk)
    {
        if (talk.Tool is { } tool && execute(new TakeTool(tool)) == Result.OK) _text = display.Chu[$"tang.{talk.VillagerId}.{tool}"];
        else SayNext(talk);
        panel.Open(display.Chu[$"dan_lang.{talk.VillagerId}"], display.Chu["nut.thoi"], Choices, stays: true, () => _text);
    }

    private IReadOnlyList<Choice> Choices()
    {
        List<Choice> choices = [];
        if (sim.TalkHere() is not { } talk) return choices;
        if (talk.Relic is { } relic) choices.Add(new Choice(display.Text("nut.dua", ("mon", display.Item(relic))), "", () => Give(relic), $"mon.{relic}"));
        if (talk.Lines.Count > 1) choices.Add(new Choice(display.Chu["nut.nghe_tiep"], "", () => SayNext(talk)));
        return choices;
    }

    private void SayNext(Conversation talk)
    {
        if (!_heard.TryGetValue(talk.VillagerId, out HashSet<string>? heard)) _heard[talk.VillagerId] = heard = [];
        string? line = Fresh();
        if (line == null)
        {
            heard.Clear();
            line = Fresh()!;
        }
        heard.Add(line);
        _text = display.Chu[$"noi.{talk.VillagerId}.{line}"];

        string? Fresh()
        {
            foreach (string id in talk.Lines)
                if (!heard.Contains(id)) return id;
            return null;
        }
    }

    private void Give(string relic)
    {
        if (sim.TalkHere() is not { } talk || execute(new GiveRelic(relic)) != Result.OK) return;
        _text = display.Chu[$"chuyen.{relic}"];
        if (data.DanLang[talk.VillagerId].DapLe?.TryGetValue(relic, out IReadOnlyDictionary<string, int>? gifts) == true)
            _text += "\n\n" + display.Text("tin.duoc_cho", ("mon", display.Goods(gifts)));
    }
}
