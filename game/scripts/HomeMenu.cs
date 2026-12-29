using System;
using System.Collections.Generic;
using System.Linq;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Bảng Nhà mình: đủ mọi bậc và gian từ ngày đầu, cái nào chưa mở thì tối đi nhưng vẫn ghi giá và cách mở.
/// </summary>
public static class HomeMenu
{
    /// <param name="choose">Chọn bậc đầu tiên khi chưa có nhà: mở màn dựng nhà để đặt nó xuống đất.</param>
    /// <param name="extend">Dựng thêm một bậc hay một gian.</param>
    public static IReadOnlyList<Choice> Choices(GameData data, DisplayData display, ISimulation sim, Action<string> choose, Action<string> extend)
    {
        if (data.CanBang.NhaMinh is not { } rules) return [];
        TrangThaiCongTrinh[] own = [.. sim.State.Vung.SelectMany(v => v.CongTrinh).Where(c => c.Chu == null && data.CongTrinh[c.Loai].ChoNgu)];
        TrangThaiCongTrinh? home = own.FirstOrDefault(c => data.CongTrinh[c.Loai].IsFinished(c.DemDaQua));
        int tier = home == null ? -1 : rules.Bac.Select(b => b.CongTrinh).ToList().IndexOf(home.Loai);
        string? building = sim.State.Nha?.DangDung;
        IReadOnlyList<string> rooms = sim.State.Nha?.Gian ?? [];

        string Cost(IReadOnlyDictionary<string, int> goods) => string.Join(", ", goods.Select(g => $"{g.Value} {display.Chu[$"mon.{g.Key}"].ToLowerInvariant()}"));
        Choice Offer(string id, string name, IReadOnlyDictionary<string, int> goods, Result answer) => answer == Result.OK
            ? new Choice(name, Cost(goods), () => extend(id))
            : new Choice(name, $"{Cost(goods)} · {display.Chu[answer == Result.KHONG_CO_GI ? "nha.len_bac_truoc" : $"loi.{answer}"]}", () => { }, Enabled: false);
        Choice Fixed(string name, string key) => new(name, display.Chu[key], () => { }, Enabled: false);

        List<Choice> rows = [];
        foreach ((int i, BacNha bac) in rules.Bac.Index())
        {
            CongTrinh def = data.CongTrinh[bac.CongTrinh];
            string name = display.Chu[$"cong_trinh.{def.Id}"];
            if (i < tier) rows.Add(Fixed(name, "nha.da_qua"));
            else if (i == tier) rows.Add(Fixed(name, "nha.dang_o"));
            else if (building == def.Id || i == 0 && own.Length > 0) rows.Add(Fixed(name, "nha.dang_dung"));
            else if (i == 0) rows.Add(new Choice(name, Cost(def.ChiPhi), () => choose(def.Id)));
            else rows.Add(Offer(def.Id, name, def.ChiPhi, sim.Check(new ExtendHome(def.Id))));
        }
        foreach (GianNha room in rules.Gian)
        {
            string name = display.Chu[$"gian.{room.Id}"];
            if (rooms.Contains(room.Id)) rows.Add(Fixed(name, "nha.da_co"));
            else if (building == room.Id) rows.Add(Fixed(name, "nha.dang_dung"));
            else rows.Add(Offer(room.Id, name, room.ChiPhi, sim.Check(new ExtendHome(room.Id))));
        }
        rows.Add(Fixed(display.Chu["nha.xuong"], "nha.de_sau"));
        return rows;
    }
}
