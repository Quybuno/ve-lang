using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Việc làng của những người chơi máy ở lại giúp: kho làng cần món gì, theo <c>du_dinh</c> của <c>ban_choi.json</c>. Họ chỉ gom hàng và
/// phụ dựng, còn dựng gì, đặt ở đâu là việc của người chơi. Suy thẳng từ nhà cửa đang có nên không lưu riêng.
/// </summary>
internal sealed class CompanionPlans(GameData data, GameState game, LevelSystem levels, CalendarSystem calendar, IReadOnlyList<Region> regions)
{
    /// <summary>Gom hàng trước cho chừng này công trình.</summary>
    private const int Ahead = 2;

    private string Village => game.NguoiChoi.LangId;
    private IEnumerable<Region> Regions => regions.Where(r => r.State.LangId == Village);

    /// <summary>
    /// Các công trình kế tiếp làng chưa có, theo thứ tự trong dữ liệu. Bỏ qua công trình làng chưa đủ cấp để dựng, và công trình cần
    /// món lúc này chưa kiếm được: để dành hàng cho nó thì kho đầy mà không ai dựng được gì.
    /// </summary>
    public IReadOnlyList<CongTrinh> Next()
    {
        List<string> village = [.. Regions.SelectMany(r => r.State.OfVillage).Select(c => c.Loai)];
        List<CongTrinh> next = [];
        foreach (string id in data.BanChoi.DuDinh)
        {
            if (next.Count == Ahead) break;
            if (village.Remove(id)) continue;
            CongTrinh def = data.CongTrinh[id];
            if (def.CapLang <= levels.LevelOf(Village) && def.ChiPhi.All(c => Stock.InStock(c.Key) >= c.Value || CanBeFound(c.Key))) next.Add(def);
        }
        return next;
    }

    /// <summary>
    /// Hôm nay kiếm thêm được món này: có ngoài đất, dưới nền hoang mà họ còn dọn, hoặc trên thuyền, và kho còn chỗ để.
    /// </summary>
    private bool CanBeFound(string item) => Stock.RoomFor(item) > 0
        && (data.TaiNguyen.Values.Any(r => r.Ra.ContainsKey(item))
            || Regions.SelectMany(r => r.Map.Ruins).Any(r => !IsLastLayer(r) && r.Layer.Ra.ContainsKey(item))
            || calendar.BoatIsHere && data.Thuyen.Ban.ContainsKey(item));

    /// <summary>Lớp có món đồ cũ, để người chơi tự tìm thấy.</summary>
    public static bool IsLastLayer(Ruin ruin) => ruin.Lop == ruin.Def.Lop.Count - 1;

    /// <summary>Làng còn cần món này, tính cả phần nằm trên đất và trên tay mọi người.</summary>
    public bool Wants(string item) => Owned(item) < Needed(item) || Owned(item) < Needed(item) + ToSell(item) && HasRoomToSpare(item);

    /// <summary>
    /// Cất thêm món này thì kho vẫn chừa đủ chỗ cho hàng mà các công trình sắp tới còn thiếu. Không chừa thì cá, rơm để bán chất đầy
    /// kho nhỏ, gỗ không vào được nữa và làng đứng lại.
    /// </summary>
    private bool HasRoomToSpare(string item) => Stock.RoomFor(item) > Next().SelectMany(p => p.ChiPhi.Keys).Distinct().Sum(i => Math.Max(0, Needed(i) - Stock.InStock(i)));

    /// <summary>Còn thiếu món này cho công trình đứng đầu, nên kiếm nó trước.</summary>
    public bool Lacks(string item) => Next().FirstOrDefault() is { } project && Owned(item) < project.ChiPhi.GetValueOrDefault(item);

    private int Owned(string item) => Stock.InStock(item) + game.BanChoiList.Where(b => data.BanChoi.PlotOf(b.Id) == null).Sum(b => b.Than.Tay is { } hand && hand.Mon == item ? hand.So : 0)
        + Regions.SelectMany(r => r.State.DongList.Where(d => d.Mon == item && !game.IsOnPlot(data, r.State, d.O))).Sum(d => d.So);

    /// <summary>Còn muốn câu thêm không. Mọi loài tính chung một mức, để kho không đầy cá.</summary>
    public bool WantsFish() => data.Ca.Select(f => f.Mon).Distinct().ToArray() is var fish && fish.Any(data.Thuyen.ThuMua.ContainsKey) && fish.Sum(Owned) < fish.Max(ToSell) && fish.All(HasRoomToSpare);

    /// <summary>Phần trong kho không để dành cho việc gì, đem bán được.</summary>
    public int Surplus(string item) => Math.Max(0, Stock.InStock(item) - Math.Max(Needed(item), Stock.KeepOf(item)));

    /// <summary>
    /// Kho đã đầy mà vẫn thiếu hàng cho công trình này. Để dành tiếp cũng vô ích, nên nhường hàng cho công trình sau hoặc đem bán, kho
    /// vơi rồi gom lại.
    /// </summary>
    private bool HasNoRoomFor(CongTrinh def) => def.ChiPhi.Any(c => c.Value - Stock.InStock(c.Key) is > 0 and var missing && Stock.RoomFor(c.Key) < missing);

    /// <summary>Để dành cho công trình kế tiếp, và lúc nào cũng có sẵn một ít cho thứ người chơi tự chọn dựng.</summary>
    private int Needed(string item) => data.BanChoi.GiuKho.GetValueOrDefault(item) + Next().Where(p => !HasNoRoomFor(p)).Sum(p => p.ChiPhi.GetValueOrDefault(item));

    /// <summary>Phần kiếm thêm để bán, nhiều dần theo số ngày kể từ chuyến thuyền trước.</summary>
    private int ToSell(string item) => data.Thuyen.ThuMua.ContainsKey(item) && !calendar.BoatIsHere ? data.BanChoi.DuTru * calendar.DaysSinceBoat : 0;

    private VillageStock Stock => Regions.First().Stock;
}
