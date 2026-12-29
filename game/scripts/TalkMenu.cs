using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Trò chuyện với một người: một câu, nút nghe câu kế, nút đưa món đồ cũ người đó muốn xem, và nút tặng món đang cầm. Sắp tới hội thì người chủ trì nhận thêm đồ góp. Người đó có công cụ muốn tặng thì tặng ngay lúc vừa chào. Lần sau lại gần thì nghe
/// tiếp câu chưa nghe, không lặp lại câu vừa rồi.
/// </summary>
public sealed class TalkMenu(GameData data, DisplayData display, ISimulation sim, ChoicePanel panel, Func<ICommand, Result> execute)
{
    /// <summary>Những câu mỗi người đã nói trong lượt này. Nói hết rồi thì quay lại từ đầu.</summary>
    private readonly Dictionary<string, HashSet<string>> _heard = [];
    private string _text = "";

    /// <summary>Câu vừa mở ra nhờ món quà, được kể ngay lần nghe tiếp.</summary>
    private string? _unlocked;

    public void Open(Conversation talk)
    {
        execute(new GreetVillager());
        if (talk.Tool is { } tool && execute(new TakeTool(tool)) == Result.OK) _text = display.Chu[$"tang.{talk.VillagerId}.{tool}"];
        else if (talk.Meal) _text = display.Chu[$"moi_an.{talk.VillagerId}"];
        else SayNext(talk);
        _unlocked = null;
        panel.Open(TitleOf(talk.VillagerId), display.Chu["nut.thoi"], Choices, stays: true, () => _text);
    }

    /// <summary>Chưa thân thì chỉ có tên, để không thành bảng điểm ngay từ câu chào đầu.</summary>
    private string TitleOf(string person) => sim.FriendshipWith(person) is > 0 and var level
        ? display.Text("hoi.than_thiet", ("ten", display.Chu[$"dan_lang.{person}"]), ("muc", level), ("het", data.CanBang.ThanThiet.Muc.Count))
        : display.Chu[$"dan_lang.{person}"];

    private IReadOnlyList<Choice> Choices()
    {
        List<Choice> choices = [];
        if (sim.TalkHere() is not { } talk) return choices;
        if (talk.Relic is { } relic) choices.Add(new Choice(display.Text("nut.dua", ("mon", display.Item(relic))), "", () => Give(relic), $"mon.{relic}"));
        if (talk.Gift is { } gift) choices.Add(new Choice(display.Text("nut.tang", ("mon", display.Item(gift))), "", () => GiveGift(gift), $"mon.{gift}"));
        choices.AddRange(talk.Requests.Select(r => new Choice(display.Text("nut.giup", ("mon", display.Goods(r.Mon))), "", () => Help(r))));
        choices.AddRange(talk.FestivalGifts.Select(g => new Choice(display.Text("nut.gop", ("ten", display.Chu[$"gop.{g.Id}"]), ("gia", PriceOf(g))), "", () => GiveToFestival(g))));
        if (talk.Meal) choices.Insert(0, new Choice(display.Chu["nut.nhan_bat"], "", () => AcceptMeal(talk.VillagerId), "bat_com"));
        string person = talk.VillagerId;
        if (talk.Shift is { Active: true }) choices.Add(new Choice(display.Chu["buoi.thoi"], "", () => Drop(person)));
        else if (talk.Shift is { CanAccept: true }) choices.Add(new Choice(display.Chu["buoi.nhan"], display.Chu[$"buoi.{person}"], () => Accept(person)));
        if (talk.CanSpend) choices.Add(new Choice(display.Text("the.dua", ("so", talk.Tags)), "", () => Spend(person)));
        if (talk.Lines.Count > 1) choices.Add(new Choice(display.Chu["nut.nghe_tiep"], "", () => SayNext(talk)));
        return choices;
    }

    private void SayNext(Conversation talk)
    {
        // Khách từ làng khác thì chỉ nghe một câu chào.
        if (talk.Lines.Count == 0)
        {
            _text = display.Chu[$"khach.{talk.VillagerId}"];
            return;
        }
        if (!_heard.TryGetValue(talk.VillagerId, out HashSet<string>? heard)) _heard[talk.VillagerId] = heard = [];
        string? line = _unlocked ?? Fresh();
        _unlocked = null;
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

    private void Accept(string person)
    {
        if (execute(new AcceptShift()) != Result.OK || sim.TalkHere()?.Shift is not { } shift) return;
        _text = display.Text("buoi.dang", ("ten", display.Chu[$"dan_lang.{person}"]), ("viec", display.Chu[$"buoi.{person}"]), ("xong", shift.Done), ("can", shift.Needed));
    }

    private void Drop(string person)
    {
        if (execute(new DropShift()) == Result.OK) _text = display.Text("buoi.moi", ("viec", display.Chu[$"buoi.{person}"]));
    }

    private void Spend(string person)
    {
        if (execute(new SpendTag()) == Result.OK) _text = display.Chu[$"the.{person}"];
    }

    private void AcceptMeal(string host)
    {
        if (execute(new AcceptMeal()) == Result.OK) _text = display.Chu[$"moi_an.{host}.xong"];
    }

    private void GiveGift(string item)
    {
        if (sim.TalkHere() is not { } before || execute(new GiveGift(item)) != Result.OK) return;
        bool liked = data.DanLang[before.VillagerId].Thich?.Contains(item) == true;
        _text = display.Chu[$"qua.{before.VillagerId}.{(liked ? "thich" : "khac")}"];
        _unlocked = sim.TalkHere()?.Lines.Except(before.Lines).FirstOrDefault();
    }

    /// <summary>Ví dụ "10 gạo, 50 xu".</summary>
    private string PriceOf(GopHoi gift)
    {
        string goods = display.Goods(gift.Mon ?? new Dictionary<string, int>()), money = gift.Xu > 0 ? display.Text("hud.xu", ("xu", gift.Xu)) : "";
        return string.Join(", ", new[] { goods, money }.Where(part => part != ""));
    }

    /// <summary>Chưa đủ thì người ta nói còn thiếu gì, không mất gì.</summary>
    private void GiveToFestival(GopHoi gift) => _text = execute(new GiveToFestival(gift.Id)) switch
    {
        Result.OK => display.Chu[$"cam_on.{gift.Id}"],
        Result.THIEU_XU => display.Text("hoi.thieu_gop", ("mon", display.Text("hud.xu", ("xu", gift.Xu - sim.State.Xu)))),
        _ => display.Text("hoi.thieu_gop", ("mon", display.Goods(gift.Mon!.Where(g => sim.InStock(g.Key) < g.Value).ToDictionary(g => g.Key, g => g.Value - sim.InStock(g.Key))))),
    };

    /// <summary>Chưa đủ hàng thì đọc lại lời nhờ và nói còn thiếu gì, không mất gì.</summary>
    private void Help(LoiNho request)
    {
        bool done = execute(new HelpRequest(request.Id)) == Result.OK;
        _text = display.Chu[$"{(done ? "giup_xong" : "loi_nho")}.{request.Id}"];
        if (!done) _text += "\n\n" + display.Text("hoi.thieu_gop", ("mon", display.Goods(request.Mon.Where(m => sim.InStock(m.Key) < m.Value).ToDictionary(m => m.Key, m => m.Value - sim.InStock(m.Key)))));
        else if (request.Tra is { } gifts) _text += "\n\n" + display.Text("tin.duoc_cho", ("mon", display.Goods(gifts)));
    }

    private void Give(string relic)
    {
        if (sim.TalkHere() is not { } talk || execute(new GiveRelic(relic)) != Result.OK) return;
        _text = display.Chu[$"chuyen.{relic}"];
        if (data.DanLang[talk.VillagerId].DapLe?.TryGetValue(relic, out IReadOnlyDictionary<string, int>? gifts) == true)
            _text += "\n\n" + display.Text("tin.duoc_cho", ("mon", display.Goods(gifts)));
    }
}
