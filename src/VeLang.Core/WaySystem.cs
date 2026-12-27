using VeLang.Data;

namespace VeLang.Core;

/// <summary>Các lối sang vùng khác của một vùng, và lối nào đã mở: có lối chờ làng lên cấp, có lối chờ một cây cầu.</summary>
internal sealed class WaySystem(GameData data, TrangThaiVung state, LevelSystem levels)
{
    private IReadOnlyList<LoiDi> All => data.BanDo[state.BanDo].LoiDi;

    public IEnumerable<LoiDi> Open => All.Where(IsOpen);

    /// <summary>Lối đang mở ở ô này, bước vào là sang vùng bên kia.</summary>
    public LoiDi? OpenAt(Tile t) => All.FirstOrDefault(way => way.O == t) is { } way && IsOpen(way) ? way : null;

    public LoiDi? ClosedAt(Tile t) => All.FirstOrDefault(way => way.O == t) is { } way && !IsOpen(way) ? way : null;

    private bool IsOpen(LoiDi way) => way.MoKhi is not { } when
        || !(levels.LevelOf(state.LangId) < when.CapLang)
        && (when.CongTrinh is not { } bridge || state.CongTrinhList.Exists(c => c.Loai == bridge && data.CongTrinh[bridge].IsFinished(c.DemDaQua)));
}
