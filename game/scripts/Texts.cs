using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Ghép chữ lấy từ <c>data/chu</c>.</summary>
public static class Texts
{
    /// <summary>Lấy một câu và điền các chỗ trống như <c>{ten}</c>.</summary>
    public static string Text(this DisplayData display, string key, params (string Name, object Value)[] blanks) =>
        blanks.Aggregate(display.Chu[key], (text, b) => text.Replace($"{{{b.Name}}}", b.Value.ToString()));

    /// <summary>Tên một món ở giữa câu, ví dụ "hạt ngô".</summary>
    public static string Item(this DisplayData display, string item) => display.Chu[$"mon.{item}"].ToLowerInvariant();

    /// <summary>Tên việc của phím E. Gieo hạt thì nói luôn mấy đêm chín và được gì, dọn nền thì nói đang tới lớp nào, trò chuyện thì nói với ai.</summary>
    public static string Action(this DisplayData display, Hint hint, GameData data, ISimulation sim) =>
        sim.Map is var map && map.RuinOn(hint.Tile) is { } ruin
            ? display.Text($"viec.{hint.ActionId}", ("lop", display.Chu[$"lop.{ruin.Layer.Id}"]), ("nhat", ruin.HitsLeft))
        : hint.VillagerId is { } person ? display.Text($"viec.{hint.ActionId}", ("ten", display.Chu[$"dan_lang.{person}"]))
        : hint.Animal is { } animal ? display.Text($"viec.{hint.ActionId}", ("ten", display.NameOf(animal)))
        : hint.ActionId == RuleIds.ChoAn ? display.Text($"viec.{hint.ActionId}", ("con", display.Chu[$"vat_nuoi.{data.CongTrinh[map.BuildingAtDoor(hint.Tile)!.Loai].Nuoi!.Keys.First()}"].ToLowerInvariant()))
        : hint.ActionId == RuleIds.LamXuong ? display.Text($"{hint.ActionId}.{map.BuildingAtDoor(hint.Tile)!.Loai}", ("mon", display.Item(hint.ItemId!)))
        : hint.ActionId == RuleIds.MoiCom ? display.Text($"viec.{hint.ActionId}", ("mon", sim.SharedMeal is { } meal ? display.Goods(meal) : display.MealNeeds(data)))
        : hint.ActionId == RuleIds.MuaBan && map.BuildingAtDoor(hint.Tile) != null ? display.Chu["viec.mua_ban_cho"]
        : hint.ItemId is { } seed && data.CropFrom(seed) is { } crop
            ? display.Text(crop.MocLaiSau != null ? "viec.gieo_moc_lai" : $"viec.{hint.ActionId}", ("mon", display.Item(seed)), ("dem", crop.SoDemChin), ("ra", display.Goods(crop.Ra)))
            : display.Chu[$"viec.{hint.ActionId}"];

    /// <summary>Món này no tới đâu và cho lợi gì, hoặc kho còn thiếu gì.</summary>
    public static string DishDetail(this DisplayData display, DishNow dish, GameData data)
    {
        if (!dish.IsReady)
        {
            string[] missing = [.. dish.Missing.Count > 0 ? [display.Goods(dish.Missing)] : (string[])[], .. dish.MissingFish > 0 ? [display.Text("bua.ca", ("so", dish.MissingFish))] : (string[])[]];
            return display.Text("bua.con_thieu", ("mon", string.Join(", ", missing)));
        }
        string full = display.Chu[dish.Dish.No >= data.CanBang.SinhTon!.BungDay * 0.45 ? "bua.no_lau" : "bua.no_vua"];
        return dish.Dish.LoiThe is { } gain ? $"{full}, {display.Chu[$"bua.{gain.Loai}"]}" : full;
    }

    /// <summary>Ăn xong món gì thì báo một câu. Null khi được người ta mời, vì họ đã nói rồi.</summary>
    public static string? MealNews(this DisplayData display, string foodId, GameData data) =>
        !data.MonAn.TryGetValue(foodId, out MonAn? dish) ? data.Mon.ContainsKey(foodId) ? display.Text("tin.an_xong", ("mon", display.Item(foodId))) : null
        : dish.LoiThe is { } gain ? display.Text("tin.an_xong_loi", ("mon", display.Chu[$"mon_an.{foodId}"].ToLowerInvariant()), ("loi", display.Chu[$"bua.{gain.Loai}"]))
        : display.Text("tin.an_xong", ("mon", display.Chu[$"mon_an.{foodId}"].ToLowerInvariant()));

    /// <summary>Nấu được bữa cơm mới bằng những cách nào.</summary>
    public static string MealNeeds(this DisplayData display, GameData data) => string.Join(" hoặc ", data.CanBang.DoiCong!.Com.Select(display.Goods));

    /// <summary>Kho thiếu gì để làm việc ở công trình này: thức ăn của con vật, hoặc nguyên liệu của xưởng.</summary>
    public static string Needs(this DisplayData display, CongTrinh def, GameData data) =>
        def.CheBien is { } work ? string.Join(" hoặc ", work.CongThuc.Select(r => display.Goods(r.Vao)).Distinct())
        : string.Join(", ", def.Nuoi!.Keys.SelectMany(id => data.VatNuoi[id].Foods()).SelectMany(food => food.Keys).Distinct().Select(display.Item));

    /// <summary>Tên người chơi đặt, chưa đặt thì gọi theo loài.</summary>
    public static string NameOf(this DisplayData display, TrangThaiVatNuoi animal) => animal.Ten ?? display.Chu[$"vat_nuoi.{animal.Loai}"].ToLowerInvariant();

    /// <summary>Một câu về thứ đang nhìn. Công trình dựng được thì dùng lại câu mô tả ở màn dựng nhà.</summary>
    public static string Sight(this DisplayData display, string id, GameData data, ISimulation sim) =>
        display.Text(display.Chu.ContainsKey($"xem.{id}") ? $"xem.{id}" : $"mo_ta.{id}",
            ("ngay", (data.CongTrinh.ContainsKey(id) ? sim.NextMarketDay(id) : sim.NextBoatDay) is { } day ? display.DayName(data, sim, day) : ""));

    /// <summary>Ví dụ "2 hộ dọn về, kho chung, 2 nhà ngói ba gian".</summary>
    public static string LevelNeeds(this DisplayData display, int households, IReadOnlyDictionary<string, int> buildings) => string.Join(", ",
        (households > 0 ? [display.Text("muc_tieu.ho", ("so", households))] : Array.Empty<string>())
        .Concat(buildings.Select(b => (b.Value > 1 ? $"{b.Value} " : "") + display.Chu[$"cong_trinh.{b.Key}"].ToLowerInvariant())));

    /// <summary>Công trình của cấp sau thì khi nào dựng được. Cấp kế tiếp chỉ kể phần còn thiếu, cấp xa hơn kể đủ điều kiện.</summary>
    public static string HowToUnlock(this DisplayData display, CongTrinh def, GameData data, ISimulation sim)
    {
        CapLang level = data.CapLang[def.CapLang - 1];
        (string, object) name = ("ten", display.Chu[$"cap_lang.{level.Id}"]);
        return sim.NextLevel is { } next && next.LevelId == level.Id
            ? display.Text("dung.mo_cap_ke", name, ("thieu", display.LevelNeeds(next.Households, next.Buildings)))
            : display.Text("dung.mo_cap_xa", name, ("cap", def.CapLang), ("can", display.LevelNeeds(level.HoMoi, level.CongTrinh)));
    }

    /// <summary>Mảnh giấy cài ở cửa nhà trống: một câu gợi, rồi nói rõ cần dựng gì thì người ấy về.</summary>
    public static string LetterText(this DisplayData display, HouseLetter letter) =>
        display.Text("nhan.giay", ("loi", display.Chu[$"nhan.{letter.VillagerId}"])) + "\n"
        + (letter.Building is { } waits ? display.Text("nhan.con_cho", ("nha", display.Chu[$"cong_trinh.{waits}"].ToLowerInvariant())) : display.Chu["nhan.sap_ve"]);

    /// <summary>Ngày thứ mấy trong mùa. Rơi vào mùa sau thì nói rõ, ví dụ "2 mùa hạ".</summary>
    public static string DayName(this DisplayData display, GameData data, ISimulation sim, int day) =>
        data.ThoiTiet.DayOfSeason(day) is var date && data.ThoiTiet.SeasonOf(day) is var season && season == sim.Season ? $"{date}"
        : display.Text("ngay.mua_sau", ("ngay", date), ("mua", display.Chu[$"mua.{season}"].ToLowerInvariant()));

    /// <summary>Như <see cref="Goods"/>, và có thể có cả tiền, ví dụ "50 xu, 20 gỗ".</summary>
    public static string GoodsOrMoney(this DisplayData display, IReadOnlyDictionary<string, int> goods) =>
        string.Join(", ", goods.Select(g => g.Key == RuleIds.Xu ? display.Text("so.xu", ("xu", g.Value)) : $"{g.Value} {display.Item(g.Key)}"));

    /// <summary>Đếm tới mấy thì xong, để hiện "4/6". Ngủ qua đêm thì số ngày không phải thứ để đếm.</summary>
    public static int Steps(this Dich goal) => goal.Loai == RuleIds.QuaNgay ? 1 : goal.So;

    /// <summary>Tên một việc và đã được mấy phần, ví dụ "Gieo ngô, 4 trên 6". Việc chỉ làm một lần thì chỉ có tên.</summary>
    public static string Progress(this DisplayData display, string key, int count, int all) =>
        all == 1 ? display.Chu[key] : display.Text("so.duoc_may", ("viec", display.Chu[key]), ("so", count), ("tong", all));

    /// <summary>Ví dụ "60 gỗ, 40 rơm".</summary>
    public static string Goods(this DisplayData display, IReadOnlyDictionary<string, int> goods) =>
        string.Join(", ", goods.Select(g => $"{g.Value} {display.Item(g.Key)}"));
}
