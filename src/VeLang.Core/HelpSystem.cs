using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Những việc nhẹ đi chỉ vì làng có thêm người: người chơi gánh được nhiều hơn, công trình xong sớm hơn. Suy thẳng từ
/// những ai đang ở làng nên không lưu riêng.
/// </summary>
internal sealed class HelpSystem(GameData data, GameState game)
{
    /// <summary>Người chơi mang được tối đa chừng này mỗi chuyến.</summary>
    public int CarryLimit => data.CanBang.NguoiChoi.SucGanh + People(game.NguoiChoi.LangId).Sum(p => p.ThemSucGanh);

    /// <summary>Số đêm để dựng xong một công trình mới đặt ở làng này.</summary>
    public int NightsToBuild(CongTrinh def, string village) => Math.Min(def.SoDem, Math.Max(1, def.SoDem - People(village).Sum(p => p.BotDem)));

    private IEnumerable<DanLang> People(string village) =>
        game.VungList.Where(v => v.LangId == village).SelectMany(v => v.DanLangList).Select(p => data.DanLang[p.Loai]);
}
