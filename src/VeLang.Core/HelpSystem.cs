using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Những việc nhẹ đi chỉ vì làng có thêm người: người chơi gánh được nhiều hơn, công trình xong sớm hơn. Suy thẳng từ
/// những ai đang ở làng nên không lưu riêng. Kho cũng vậy: có xưởng mộc thì có xe đẩy, có trâu và đường gạch thì có xe trâu.
/// </summary>
internal sealed class HelpSystem(GameData data, GameState game)
{
    /// <summary>Người chơi mang được tối đa chừng này mỗi chuyến.</summary>
    public int CarryLimit => data.CanBang.NguoiChoi.SucGanh + People(game.NguoiChoi.LangId).Sum(p => p.ThemSucGanh);

    /// <summary>Riêng người chơi: thêm phần của gùi, người chơi máy không được ké.</summary>
    public int PlayerCarryLimit => CarryLimit + (game.CongCuList.Max(tool => data.CongCu[tool].SucGanh - data.CanBang.NguoiChoi.SucGanh) ?? 0);

    /// <summary>Số đêm để dựng xong một công trình mới đặt ở làng này.</summary>
    public int NightsToBuild(CongTrinh def, string village) => Math.Min(def.SoDem, Math.Max(1, def.SoDem - People(village).Sum(p => p.BotDem)));

    /// <summary>Kho của làng đang ở bậc mấy, 0 là như lúc mới dựng.</summary>
    public int StoreLevel(string village) => Steps.TakeWhile(step => step.Can.All(need => CountOf(need.Key, village) >= need.Value)).Count();

    /// <summary>Sức chứa và tầm của một kho, tính theo bậc hiện giờ của làng.</summary>
    public Kho Upgraded(Kho storage, string village) =>
        StepOf(village) is { } step ? storage with { SucChua = (int)Math.Round(storage.SucChua * step.HeSo), Tam = Math.Max(storage.Tam, step.Tam) } : storage;

    /// <summary>Dân làng chở được chừng này mỗi chuyến.</summary>
    public int HaulLimit(string village) => StepOf(village)?.SucGanh ?? data.CanBang.DanLang.SucGanh;

    private IReadOnlyList<BacKho> Steps => data.CanBang.NangKho ?? [];

    private BacKho? StepOf(string village) => Steps.ElementAtOrDefault(StoreLevel(village) - 1);

    /// <summary>Làng có mấy con vật, hoặc mấy công trình đã xong, thuộc loại này.</summary>
    private int CountOf(string kind, string village) => game.VungList.Where(v => v.LangId == village)
        .Sum(v => v.VatNuoiList.Count(a => a.Loai == kind) + v.OfVillage.Count(c => c.Loai == kind && data.CongTrinh[c.Loai].IsFinished(c.DemDaQua)));

    private IEnumerable<DanLang> People(string village) =>
        game.VungList.Where(v => v.LangId == village).SelectMany(v => v.DanLangList).Select(p => data.DanLang[p.Loai]);
}
