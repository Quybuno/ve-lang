using VeLang.Data;

namespace VeLang.Core;

/// <summary>Kỳ chuyện đang kể ở chỗ tụ họp.</summary>
/// <param name="Part">Kỳ thứ mấy, đếm từ 1.</param>
/// <param name="Line">Đang ở câu thứ mấy, đếm từ 0.</param>
/// <param name="Speaker">Người đang nói câu ấy.</param>
public sealed record StoryNow(string ThreadId, int Part, int Line, string Speaker);

/// <summary>
/// Chuyện nối kỳ: tối nào người chơi ra ngồi cùng thì dân làng kể tiếp một kỳ. Không ra thì kỳ ấy cứ chờ, nên không ai lỡ chuyện và
/// không ai phải vội.
/// </summary>
internal sealed class StorySystem(GameData data, GameState game, TrangThaiVung state, ChoreSystem chores, VillagerSystem villagers, FestivalSystem festivals, ConditionSystem conditions, List<IGameEvent> events)
{
    /// <summary>Đã bắt đầu nghe thì ngồi xa thêm chừng này ô vẫn còn nghe được.</summary>
    private const int Leeway = 2;

    /// <summary>Câu đang nói. Null khi không ai kể gì.</summary>
    public StoryNow? Now => game.DangKe is not { } telling ? null
        : LineOf(data, telling) is var line && data.MachChuyen[telling.Mach].Ky[telling.Ky - 1].Noi is var cast
            ? new StoryNow(telling.Mach, telling.Ky, line, cast[line]) : null;

    /// <summary>Kỳ đang chờ người chơi ra nghe, và người sẽ mở lời. Null khi tối nay chưa có gì để kể, hoặc đang kể rồi.</summary>
    public StoryNow? Waiting => game.DangKe == null && Next() is var (thread, part) ? new StoryNow(thread.Id, part, 0, thread.Ky[part - 1].Noi[0]) : null;

    /// <summary>Người đang nói, để ai ngồi quanh cũng quay về phía đó.</summary>
    public static string? SpeakerIn(GameData data, GameState game) =>
        game.DangKe is { } telling ? data.MachChuyen[telling.Mach].Ky[telling.Ky - 1].Noi[LineOf(data, telling)] : null;

    /// <summary>Chỉ gọi ở vùng người chơi đang đứng, và không gọi lúc đêm trôi nhanh.</summary>
    public void Step()
    {
        if (data.CanBang.KeChuyen is not { } rules) return;
        if (game.DangKe is not { } telling)
        {
            if (game.BuocTrongNgay % data.CanBang.DanLang.BuocTimViec == 0 && IsNear(rules.Tam) && Next() is var (thread, part))
                game.DangKe = new DangKe(thread.Id, part, Buoc: 0);
            return;
        }
        KyChuyen now = data.MachChuyen[telling.Mach].Ky[telling.Ky - 1];
        if (!IsNear(rules.Tam + Leeway) || !now.Noi.All(IsSeated)) game.DangKe = null;   // lần sau kể lại từ đầu kỳ
        else if (telling.Buoc + 1 < now.Noi.Count * StepsPerLine(data)) game.DangKe = telling with { Buoc = telling.Buoc + 1 };
        else
        {
            game.DangKe = null;
            game.ChuyenDaNgheList.RemoveAll(h => h.LangId == state.LangId && h.Mach == telling.Mach);
            game.ChuyenDaNgheList.Add(new DaNgheChuyen(state.LangId, telling.Mach, telling.Ky, game.Ngay));
            events.Add(new StoryHeard(telling.Mach, telling.Ky, Last: telling.Ky == data.MachChuyen[telling.Mach].Ky.Count));
        }
    }

    /// <summary>
    /// Kỳ sẽ kể tối nay. Mỗi tối một kỳ. Mạch đang dở thì kể tiếp, dở vì còn thiếu điều kiện hay thiếu người thì mới mở mạch khác. Tối có
    /// hội hay bữa cơm mới thì chỉ kể chuyện của dịp ấy.
    /// </summary>
    private (MachChuyen Thread, int Part)? Next()
    {
        if (Heard.Any(h => h.Ngay == game.Ngay)) return null;
        MachChuyen[] unfinished = [.. data.MachChuyen.Values.Where(m => PartsHeard(m) < m.Ky.Count && (m.Khi?.Hoi != null) == (festivals.Now != null))];
        MachChuyen[] open = [.. unfinished.Where(m => PartsHeard(m) > 0)];
        foreach (MachChuyen thread in open.Length >= data.CanBang.KeChuyen!.MoCungLuc ? open : [.. open, .. unfinished.Except(open)])
            if (IsReady(thread, thread.Ky[PartsHeard(thread)])) return (thread, PartsHeard(thread) + 1);
        return null;
    }

    private bool IsReady(MachChuyen thread, KyChuyen part) =>
        part.Noi.All(IsSeated) && state.DanLangList.Find(v => v.Loai == part.Noi[0]) is { } first
        && (thread.Khi == null || conditions.Fits(thread.Khi, first)) && (part.Khi == null || conditions.Fits(part.Khi, first));

    private bool IsSeated(string person) => state.DanLangList.Find(v => v.Loai == person) is { } v && villagers.IsAtGathering(v);

    private bool IsNear(double tiles) => chores.GatheringPlace is var place && game.NguoiChoi is var player
        && Math.Sqrt(Math.Pow(player.X - place.X - 0.5, 2) + Math.Pow(player.Y - place.Y - 0.5, 2)) <= tiles;

    private IEnumerable<DaNgheChuyen> Heard => game.ChuyenDaNgheList.Where(h => h.LangId == state.LangId);

    private int PartsHeard(MachChuyen thread) => Heard.FirstOrDefault(h => h.Mach == thread.Id)?.Ky ?? 0;

    private static int LineOf(GameData data, DangKe telling) => telling.Buoc / StepsPerLine(data);

    private static int StepsPerLine(GameData data) => Math.Max(1, (int)Math.Round(data.CanBang.KeChuyen!.GiayMoiCau * data.CanBang.BuocMoiGiay));
}
