using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Nói chuyện với một người hàng xóm (phím T): chào, nhờ một việc, tặng món đang ôm, đưa món họ đang thiếu. Mỗi người nói bằng lời của
/// mình; câu nào người đó chưa có thì lấy câu chung. Bảng này chỉ đọc trạng thái và gửi lệnh, luật nằm ở lõi.
/// </summary>
public sealed class NeighbourTalk(GameData data, DisplayData display, ISimulation sim, ChoicePanel panel, Func<ICommand, Result> execute)
{
    private string _id = "", _text = "";
    private bool _asking;
    private int _chats;

    private TrangThaiBanChoi? Person => sim.State.BanChoi?.FirstOrDefault(b => b.Id == _id);

    /// <returns>Sai nếu không có ai đủ gần.</returns>
    public bool Open()
    {
        if (sim.CompanionHere() is not { } id) return false;
        (_id, _asking) = (id, false);
        bool stranger = sim.Familiarity(id) == 0;
        // Đọc chuyện họ sắp nhắc trước khi chào, vì chào xong thì lõi đánh dấu là đã nhắc.
        KyNiem? told = Person!.QuanHe?.KyNiem?.LastOrDefault(m => !m.DaNhac);
        if (execute(new GreetCompanion(id)) != Result.OK) return false;
        _text = stranger ? Line("lan_dau") : told != null ? Recall(told) : Chat();
        if (Person.Xin is { } wanted) _text += "\n\n" + Line("xin", ("mon", Goods(wanted.Mon)));
        panel.Open(Title(), display.Chu["nut.thoi"], Choices, stays: true, () => _text);
        return true;
    }

    private string Title() => display.Text("hang_xom.tieu_de", ("ten", display.Chu[CompanionLook.Key(_id)]), ("bac", display.Chu[$"hang_xom.bac.{Math.Max(1, sim.Familiarity(_id))}"]));

    private IReadOnlyList<Choice> Choices()
    {
        if (Person is not { } b) return [];
        if (_asking)
            return [.. data.BanChoi.Nho.Keys.Select(wish => new Choice(display.Chu[$"nho.{wish}"], "", () => Ask(wish))),
                new Choice(display.Chu["hang_xom.quay_lai"], "", () => _asking = false)];
        List<Choice> choices = [new(display.Chu["hang_xom.nho"], "", () => (_asking, _text) = (true, display.Chu["hang_xom.hoi_viec"]))];
        if (b.IsHelping) choices.Add(new Choice(display.Chu["hang_xom.thoi_nho"], "", Dismiss));
        if (sim.Check(new GiveToCompanion(_id)) == Result.OK) choices.Add(new Choice(display.Text("hang_xom.dua", ("mon", Goods(b.Xin!.Mon))), "", Give, $"mon.{b.Xin!.Mon}"));
        if (sim.Check(new GiftCompanion(_id)) == Result.OK && sim.State.NguoiChoi.Tay is { } hand)
            choices.Add(new Choice(display.Text("hang_xom.tang", ("mon", Goods(hand.Mon))), "", Gift, $"mon.{hand.Mon}"));
        choices.Add(new Choice(display.Chu["hang_xom.noi"], "", () => _text = Chat()));
        return choices;
    }

    private void Ask(string wish)
    {
        _asking = false;
        Result answer = execute(new AskHelpers(_id, wish));
        if (answer == Result.OK) _text = Line("nhan");
        // Đang đứng xa mất rồi thì không có lời từ chối nào để nói.
        else if (answer != Result.KHONG_CO_GI) _text = Line($"loi.{answer}");
    }

    private void Dismiss()
    {
        if (execute(new AskHelpers(_id, null)) == Result.OK) _text = Line("thoi");
    }

    private void Gift()
    {
        bool liked = sim.State.NguoiChoi.Tay is { } hand && data.BanChoi.PersonOf(_id).Qua?.Contains(hand.Mon) == true;
        if (execute(new GiftCompanion(_id)) == Result.OK) _text = Line(liked ? "qua_thich" : "qua");
    }

    private void Give()
    {
        if (execute(new GiveToCompanion(_id)) != Result.OK) return;
        _text = Person?.Xin is { } rest ? Line("xin", ("mon", Goods(rest.Mon))) : Line("cam_on");
    }

    private string Chat()
    {
        string[] lines = Line("chao").Split('|');
        return lines[_chats++ % lines.Length];
    }

    private string Recall(KyNiem memory) => Line($"nho.{memory.Loai}", ("ngay", DayWord(display, sim.State.Ngay - memory.Ngay)),
        ("mon", memory.Loai is Memory.Gift or Memory.Given ? Goods(memory.Mon!) : ""), ("viec", memory.Loai == Memory.Helped ? display.Chu[$"nho.{memory.Mon}"].ToLowerInvariant() : ""));

    private string Goods(string item) => display.Item(item).ToLowerInvariant();

    private string Line(string key, params (string, object)[] args) =>
        display.Text(display.Chu.ContainsKey($"hang_xom.{_id}.{key}") ? $"hang_xom.{_id}.{key}" : $"hang_xom.chung.{key}", args);

    /// <summary>"Hôm qua", "Hôm kia" hay "5 hôm trước".</summary>
    public static string DayWord(DisplayData display, int ago) => ago is >= 0 and <= 2 ? display.Chu[$"hang_xom.ngay.{ago}"] : display.Text("hang_xom.ngay.xa", ("so", ago));
}
