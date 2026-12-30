using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Các dòng của bảng mua bán với thuyền buôn hoặc ở chợ: hàng bên kia bán trước, để mới mở ra đã thấy có gì mà tiêu xu, rồi tới hàng trong kho đem bán.</summary>
public sealed class TradeMenu(GameData data, DisplayData display, ISimulation sim, Func<ICommand, Result> execute)
{
    /// <summary>Có bao nhiêu xu, và lần sau thuyền ghé hoặc chợ họp ngày nào.</summary>
    public string Note()
    {
        string money = display.Text("thuyen.ghi_chu", ("xu", sim.State.Xu));
        if (sim.ShopHere() is { Person: not null } basket) return basket.Ban.Count > 0 ? money : $"{money} {display.Chu["gio.het"]}";
        if (sim.ShopHere() is not { NextDay: { } next } shop) return money;
        string key = !shop.IsMarket ? "thuyen.ngay_toi" : shop.IsBusyDay ? "cho.phien" : "cho.ngay_thuong";
        return $"{money} {display.Text(key, ("ngay", display.DayName(data, sim, next)))}";
    }

    public IReadOnlyList<Choice> Choices() => sim.ShopHere() is not { } shop ? [] :
    [
        .. from g in shop.Ban
           where sim.Check(new BuyItem(g.Key, 1)) != Result.KHONG_CO_GI   // hạt trái mùa thì không ai bán
           let amount = shop.Con == null ? data.Thuyen.LotOf(data.Mon[g.Key]) : 1   // giỏ hàng thì mua từng món một
           let price = shop.Con == null ? Price(g.Value * amount) : $"{Price(g.Value)}, {display.Text("gio.con", ("so", shop.Con[g.Key]))}"
           select Row(new BuyItem(g.Key, amount), Named("thuyen.ban", amount, display.Item(g.Key)), price, $"mon.{g.Key}"),
        .. from a in shop.BanVatNuoi
           select Row(new BuyAnimal(a.Key), Named("thuyen.ban", 1, display.Chu[$"vat_nuoi.{a.Key}"].ToLowerInvariant()), Price(a.Value), a.Key),
        .. shop.ThuMua.Select(g => shop.Can == null ? SellRow(g.Key, g.Value, shop.Han?.GetValueOrDefault(g.Key)) : NeedRow(g.Key, g.Value, shop.Can[g.Key])),
    ];

    /// <summary>Món chủ giỏ đang cần: chỉ đưa đúng số họ cần, thiếu thì dòng mờ đi.</summary>
    private Choice NeedRow(string item, int price, int need)
    {
        int left = sim.InStock(item), spare = left - sim.KeepOf(item);
        string name = $"{display.Chu["gio.can"]}: {Named("thuyen.thu_mua", need, display.Item(item)).ToLower()}";
        return spare >= need
            ? Row(new SellGoods(item, need), name, display.Text("thuyen.con", ("xu", need * price), ("con", left - need)), $"mon.{item}")
            : new Choice(name, $"{Price(need * price)}, {display.Chu["gio.thieu"]}", () => { }, $"mon.{item}", Enabled: false);
    }

    /// <summary>Món kho không có vẫn giữ một dòng: để biết thuyền mua gì, và để các dòng không dồn lên khi vừa bán hết.</summary>
    private Choice SellRow(string item, int price, int? full)
    {
        int lot = data.Thuyen.SellLotOf(item), left = sim.InStock(item), keep = sim.KeepOf(item), amount = Math.Clamp(left - keep, 0, lot);
        string name = Named("thuyen.thu_mua", amount == 0 ? lot : amount, display.Item(item));
        return amount == 0
            ? new Choice(name, left == 0 ? display.Text("thuyen.kho_het", ("xu", price)) : display.Text("thuyen.de_danh", ("so", left)), () => { }, $"mon.{item}", Enabled: false)
            : Row(new SellGoods(item, amount), name,
                display.Text("thuyen.con", ("xu", data.Thuyen.Total(price, full ?? amount, amount)), ("con", left - amount)) + Limit(data, display, item, full), $"mon.{item}");
    }

    /// <summary>Đuôi của dòng bán: hôm nay chỗ này còn mua đủ giá bao nhiêu.</summary>
    public static string Limit(GameData data, DisplayData display, string item, int? full) =>
        full is not { } left || data.Thuyen.LimitOf(item) == int.MaxValue ? ""
        : " · " + (left > 0 ? display.Text("thuyen.con_mua", ("so", left)) : display.Chu["thuyen.qua_han"]);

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
