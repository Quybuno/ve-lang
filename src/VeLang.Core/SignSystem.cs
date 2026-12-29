using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một dấu lạ đang có ở vùng này.</summary>
/// <param name="ThreadId">Dấu của mạch chuyện nào.</param>
/// <param name="Active">Đang đúng giờ: đèn đang cháy, tiếng đang có.</param>
/// <param name="Lit">Đang tỏa sáng.</param>
/// <param name="Explained">Chuyện đã kể hết, chẳng còn gì lạ.</param>
public sealed record Sign(string ThreadId, Tile Tile, bool Active, bool Lit, bool Explained);

/// <summary>
/// Dấu lạ trong làng, mục "Khoảng trống thông tin" của GDD: người chơi thấy trước, dân làng kể vì sao sau. Suy thẳng từ trạng thái nên không lưu gì thêm.
/// </summary>
internal sealed class SignSystem(GameData data, GameState game, TrangThaiVung state, CalendarSystem calendar, ConditionSystem conditions)
{
    private readonly IReadOnlyDictionary<string, Tile> _places = data.BanDo[state.BanDo].Dau.ToDictionary(s => s.Mach, s => s.O);
    private (int Day, int Minute) _checked = (-1, -1);
    private IReadOnlyList<Sign> _now = [];

    /// <summary>Phần hình hỏi mỗi khung hình, nên chỉ tính lại khi sang phút khác.</summary>
    public IReadOnlyList<Sign> Now
    {
        get
        {
            (int, int) now = (game.Ngay, game.BuocTrongNgay / data.CanBang.BuocMoiPhutGame);
            if (_checked != now) (_checked, _now) = (now, [.. data.MachChuyen.Values.Select(SignOf).OfType<Sign>()]);
            return _now;
        }
    }

    private Sign? SignOf(MachChuyen thread)
    {
        if (thread.Dau is not { } sign || PlaceOf(thread.Id, sign) is not { } place) return null;
        int heard = game.ChuyenDaNgheList.Find(h => h.LangId == state.LangId && h.Mach == thread.Id)?.Ky ?? 0;
        if (heard >= sign.HetKy || sign.Khi != null && !conditions.Fits(sign.Khi, person: null)) return null;
        ClockTime time = data.CanBang.TimeAt(game.BuocTrongNgay);
        bool active = time.IsWithin(sign.Tu, sign.Den) && !(sign.KhongMua && calendar.IsRaining);
        return new Sign(thread.Id, place, active, Lit: active && sign.Sang, Explained: heard >= thread.Ky.Count);
    }

    /// <summary>Người chơi dựng nhà lên đúng chỗ ấy thì thôi, không có dấu nữa.</summary>
    private Tile? PlaceOf(string thread, DauLa sign)
    {
        if (sign.CongTrinh is { } kind)
            return state.OfVillage.FirstOrDefault(c => c.Loai == kind && data.CongTrinh[kind].IsFinished(c.DemDaQua)) is { } building ? data.CongTrinh[kind].AccessAt(building.O) : null;
        return _places.TryGetValue(thread, out Tile tile) && !state.CongTrinhList.Exists(c => data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(tile)) ? tile : null;
    }
}
