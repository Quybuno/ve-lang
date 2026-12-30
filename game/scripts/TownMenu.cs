using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bảng ở một quầy ngoài phố. Món không mặc cả thì chọn là mua. Món mặc cả được thì mở ra ba câu: mua, xin bớt, làm bộ bỏ đi.
/// Người bán không báo số nào ngoài giá; còn bớt được hay không là đọc ở lời đáp.
/// </summary>
public sealed class TownMenu(GameData data, DisplayData display, Pictures pictures, ISimulation sim, Func<ICommand, Result> execute)
{
    /// <summary>Món đang trả giá, null khi đang xem cả quầy.</summary>
    private string? _ware;

    private string? _said;

    public string Title() => sim.StallHere() is { } stall ? display.Chu[$"pho.{stall.Person}"] : "";

    /// <summary>Nét mặt người bán khi đang trả giá: còn vui, đang nghĩ, hay đã hết chịu.</summary>
    public Texture2D? Face()
    {
        if (sim.StallHere() is not { } stall || stall.Wares.FirstOrDefault(w => w.Id == _ware) is not { } ware) return null;
        string mood = ware.Mood switch { RuleIds.GanSat => "nghi", RuleIds.HetCo or RuleIds.MatDoi => "doi", _ => "vui" };
        return pictures.Find($"mat.{stall.Person}.{mood}");
    }

    public string Note()
    {
        if (sim.StallHere() is not { } stall) return "";
        string money = display.Text("thuyen.ghi_chu", ("xu", sim.State.Xu));
        if (stall.Person == RuleIds.SapVang) return $"{money}\n\n{display.Chu["pho.sap_vang.ghi_chu"]}";
        Ware? ware = stall.Wares.FirstOrDefault(w => w.Id == _ware);
        string? line = ware != null
            ? _said ?? (ware.Mood is { } mood ? display.Chu[$"pho.{stall.Person}.{mood}"] : display.Chu[$"pho.{stall.Person}.gia"])
            : _said ?? (stall.Line is { } key ? display.Chu[key] : null);
        List<string> lines = [money];
        if (line != null) lines.Add($"“{line}”");
        if (stall.News is { } news) lines.Add(NewsText(display, news));
        if (stall.Scarce && ware == null) lines.Add(display.Chu["pho.dang_hiem"]);
        return string.Join("\n\n", lines);
    }

    /// <summary>Tin của người hát xẩm, hoặc lời đồn về hàng đang hiếm.</summary>
    public static string NewsText(DisplayData display, string news) => news.StartsWith(RuleIds.TinHiem, StringComparison.Ordinal)
        ? display.Text("pho.tin_hiem", ("mon", Names(display, news[RuleIds.TinHiem.Length..].Split(','))))
        : display.Chu[news];

    public static string Names(DisplayData display, IEnumerable<string> items) => string.Join(", ", items.Select(i => display.Item(i).ToLowerInvariant()));

    public IReadOnlyList<Choice> Choices()
    {
        if (sim.StallHere() is not { } stall) return [];
        if (stall.Wares.FirstOrDefault(w => w.Id == _ware) is { CanHaggle: var _, Left: not 0 } ware) return Bargain(stall, ware);
        _ware = null;
        List<Choice> rows =
        [
            .. stall.Wares.Select(w => w.CanHaggle || w.Mood != null
                ? new Choice(Name(w), Price(w.Price), () => (_ware, _said) = (w.Id, null), Icon(w))
                : Row(new BuyWare(w.Id), Name(w), w.Left == 0 ? display.Chu["pho.het"] : w.Left > 0 && w.Kind == RuleIds.SapVang ? $"{Price(w.Price)}, {display.Text("gio.con", ("so", w.Left))}" : Price(w.Price), Icon(w))),
            .. stall.Wants.Select(Sell),
        ];
        if (stall.GiftItem is { } held)
            rows.Add(Row(new GiftStall(), display.Text("pho.tang", ("mon", display.Item(held).ToLowerInvariant())), "", $"mon.{held}"));
        return rows;
    }

    private IReadOnlyList<Choice> Bargain(Stall stall, Ware ware)
    {
        List<Choice> rows = [Row(new BuyWare(ware.Id), $"{display.Chu["pho.mua"]}: {Name(ware)}", Price(ware.Price), Icon(ware), then: () => (_ware, _said) = (null, display.Chu[$"pho.{stall.Person}.ban_roi"]))];
        if (ware.CanHaggle)
            rows.Add(Row(new Haggle(ware.Id), display.Chu["pho.bot"], "", null, then: () => _said = null));
        if (ware.CanWalk)
            rows.Add(Row(new WalkAway(ware.Id), display.Chu["pho.di"], "", null, then: () =>
                _said = display.Chu[$"pho.{stall.Person}.{(sim.StallHere()?.Wares.FirstOrDefault(w => w.Id == ware.Id)?.Price < ware.Price ? "goi" : "de_di")}"]));
        rows.Add(new Choice(display.Chu["pho.xem_khac"], "", () => (_ware, _said) = (null, null)));
        return rows;
    }

    private Choice Sell(Want want)
    {
        int stock = sim.InStock(want.Item), amount = Math.Clamp(stock - sim.KeepOf(want.Item), 0, want.Amount);
        string name = display.Text("thuyen.thu_mua", ("so", amount == 0 ? want.Amount : amount), ("mon", display.Item(want.Item).ToLowerInvariant()));
        return amount == 0
            ? new Choice(name, want.Amount == 0 ? display.Chu["pho.du_roi"] : display.Text("thuyen.kho_het", ("xu", want.Price)), () => { }, $"mon.{want.Item}", Enabled: false)
            : Row(new SellWare(want.Item, amount), name, Price(amount * want.Price), $"mon.{want.Item}");
    }

    private string Name(Ware w) => w.Kind switch
    {
        RuleIds.BanHat => display.Item(w.Key),
        RuleIds.BanHangLa => display.Chu[$"cong_trinh.{w.Key}"],
        RuleIds.BanRen => display.Text("pho.ren", ("ten", display.Chu[$"cong_cu.{w.Key}"].ToLowerInvariant())),
        RuleIds.BanMay => display.Chu[$"cong_cu.{w.Key}"],
        RuleIds.BanNhuom => display.Text("pho.nhuom", ("mau", display.Chu[$"mau_ao.{w.Key}"].ToLowerInvariant())),
        RuleIds.BanAn => display.Chu[$"mon_an.{w.Key}"],
        RuleIds.BanTin => display.Chu["pho.nghe_hat"],
        _ => display.Item(w.Key),
    };

    /// <summary>Hình của món, chưa vẽ thì ô màu; không có cả hai (rìu, cuốc) thì dòng đó không có biểu tượng.</summary>
    private string? Icon(Ware w)
    {
        string? key = w.Kind switch
        {
            RuleIds.BanHat or RuleIds.SapVang => $"mon.{w.Key}",
            RuleIds.BanHangLa => pictures.Find($"{w.Key}.xong") != null ? $"{w.Key}.xong" : w.Key,
            RuleIds.BanRen => w.Key,
            RuleIds.BanAn => $"mon_an.{w.Key}",
            _ => data.CongCu.ContainsKey(w.Key) ? w.Key : null,
        };
        return key != null && (pictures.Find(key) != null || display.MauTam.ContainsKey(key)) ? key : null;
    }

    /// <summary>Không làm được thì mờ đi và nói vì sao ở chỗ của giá tiền.</summary>
    private Choice Row(ICommand command, string name, string detail, string? icon, Action? then = null)
    {
        Result result = sim.Check(command);
        bool ok = result == Result.OK;
        string why = ok ? "" : display.Chu.GetValueOrDefault($"loi.{result}", "").ToLowerInvariant();
        return new Choice(name, ok || why.Length == 0 ? detail : detail.Length == 0 ? why : $"{detail}: {why}", () =>
        {
            _said = null;
            if (execute(command) == Result.OK) then?.Invoke();
        }, icon, ok);
    }

    private string Price(int money) => display.Text("thuyen.gia", ("xu", money));
}
