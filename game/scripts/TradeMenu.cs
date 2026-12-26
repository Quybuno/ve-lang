using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Các dòng của bảng mua bán với thuyền buôn: hàng thuyền bán trước, để mới mở ra đã thấy có gì mà tiêu xu, rồi tới hàng trong kho đem bán.</summary>
public sealed class TradeMenu(GameData data, DisplayData display, ISimulation sim, Func<ICommand, Result> execute)
{
    /// <summary>Có bao nhiêu xu, và lần sau thuyền ghé ngày nào.</summary>
    public string Note()
    {
        string money = display.Text("thuyen.ghi_chu", ("xu", sim.State.Xu));
        return sim.NextBoatDay != null ? $"{money} {display.Text("thuyen.ngay_toi", ("ngay", display.NextBoat(data, sim)))}" : money;
    }

    public IReadOnlyList<Choice> Choices() =>
    [
        .. from g in data.Thuyen.Ban
           where sim.Check(new BuyItem(g.Key, 1)) != Result.KHONG_CO_GI   // hạt trái mùa thì thuyền không chở tới
           let amount = data.Thuyen.LotOf(data.Mon[g.Key])
           select Row(new BuyItem(g.Key, amount), Named("thuyen.ban", amount, display.Item(g.Key)), Price(g.Value * amount), $"mon.{g.Key}"),
        .. from a in data.Thuyen.BanVatNuoi
           select Row(new BuyAnimal(a.Key), Named("thuyen.ban", 1, display.Chu[$"vat_nuoi.{a.Key}"].ToLowerInvariant()), Price(a.Value), a.Key),
        .. data.Thuyen.ThuMua.Select(g => SellRow(g.Key, g.Value)),
    ];

    /// <summary>Món kho không có vẫn giữ một dòng: để biết thuyền mua gì, và để các dòng không dồn lên khi vừa bán hết.</summary>
    private Choice SellRow(string item, int price)
    {
        int left = sim.InStock(item), keep = sim.KeepOf(item), amount = Math.Clamp(left - keep, 0, data.Thuyen.LoThuMua);
        string name = Named("thuyen.thu_mua", amount == 0 ? data.Thuyen.LoThuMua : amount, display.Item(item));
        return amount == 0
            ? new Choice(name, left == 0 ? display.Text("thuyen.kho_het", ("xu", price)) : display.Text("thuyen.de_danh", ("so", left)), () => { }, $"mon.{item}", Enabled: false)
            : Row(new SellGoods(item, amount), name, display.Text("thuyen.con", ("xu", amount * price), ("con", left - amount)), $"mon.{item}");
    }

    /// <summary>Không làm được thì mờ đi và nói vì sao ở chỗ của giá tiền.</summary>
    private Choice Row(ICommand command, string name, string detail, string icon)
    {
        Result result = sim.Check(command);
        bool ok = result == Result.OK;
        return new Choice(name, ok ? detail : $"{detail}: {display.Chu[$"loi.{result}"].ToLowerInvariant()}", () => execute(command), icon, ok);
    }

    private string Named(string key, int amount, string name) => display.Text(key, ("so", amount), ("mon", name));

    private string Price(int money) => display.Text("thuyen.gia", ("xu", money));
}
