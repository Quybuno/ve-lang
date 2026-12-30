using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một dấu lạ đang có ở vùng này.</summary>
/// <param name="ThreadId">Dấu của mạch chuyện nào.</param>
/// <param name="Key">Câu hiện ra khi tới gần là <c>dau.&lt;Key&gt;</c>.</param>
/// <param name="Picture">Hình là <c>dau.&lt;Picture&gt;.png</c>.</param>
/// <param name="Active">Đang đúng giờ: đèn đang cháy, tiếng đang có.</param>
/// <param name="Lit">Đang tỏa sáng.</param>
/// <param name="Explained">Chuyện đã kể hết, chẳng còn gì lạ.</param>
public sealed record Sign(string ThreadId, string Key, string Picture, Tile Tile, bool Active, bool Lit, bool Explained);

/// <summary>
/// Dấu lạ trong làng, mục "Khoảng trống thông tin" của GDD: người chơi thấy trước, dân làng kể vì sao sau. Suy thẳng từ trạng thái nên không lưu gì thêm.
/// </summary>
internal sealed class SignSystem(GameData data, GameState game, TrangThaiVung state, CalendarSystem calendar, ConditionSystem conditions)
{
    private readonly ILookup<string, DauCoSan> _places = data.BanDo[state.BanDo].Dau.ToLookup(s => s.Mach);
    private (int Day, int Minute) _checked = (-1, -1);
    private IReadOnlyList<Sign> _now = [];

    /// <summary>Phần hình hỏi mỗi khung hình, nên chỉ tính lại khi sang phút khác.</summary>
    public IReadOnlyList<Sign> Now
    {
        get
        {
            (int, int) now = (game.Ngay, game.BuocTrongNgay / data.CanBang.BuocMoiPhutGame);
            if (_checked != now) (_checked, _now) = (now, [.. data.MachChuyen.Values.SelectMany(SignsOf)]);
            return _now;
        }
    }

    private IEnumerable<Sign> SignsOf(MachChuyen thread)
    {
        if (thread.Dau is not { } sign) yield break;
        int heard = game.ChuyenDaNgheList.Find(h => h.LangId == state.LangId && h.Mach == thread.Id)?.Ky ?? 0;
        if (heard >= sign.HetKy || sign.Khi != null && !conditions.Fits(sign.Khi, person: null)) yield break;
        ClockTime time = data.CanBang.TimeAt(game.BuocTrongNgay);
        bool active = time.IsWithin(sign.Tu, sign.Den) && !(sign.KhongMua && calendar.IsRaining);
        foreach (DauCoSan place in PlacesOf(thread.Id, sign).Where(p => heard >= p.TuKy))
        {
            string key = place.Ten ?? thread.Id;
            yield return new Sign(thread.Id, key, place.Hinh ?? key, place.O, active, Lit: active && sign.Sang, Explained: heard >= thread.Ky.Count);
        }
    }

    /// <summary>Người chơi dựng nhà lên đúng chỗ ấy thì thôi, không có dấu nữa.</summary>
    private IEnumerable<DauCoSan> PlacesOf(string thread, DauLa sign)
    {
        if (sign.CongTrinh is { } kind)
            return state.OfVillage.FirstOrDefault(c => c.Loai == kind && data.CongTrinh[kind].IsFinished(c.DemDaQua)) is { } building
                ? [new DauCoSan(thread, data.CongTrinh[kind].AccessAt(building.O))] : [];
        return _places[thread].Where(p => !state.CongTrinhList.Exists(c => data.CongTrinh[c.Loai].FootprintAt(c.O).Contains(p.O)));
    }
}
