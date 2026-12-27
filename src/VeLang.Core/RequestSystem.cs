using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Lời nhờ của dân làng, dán ở tấm bảng cạnh chỗ cả làng hay tụ. Không có hạn, bỏ qua không mất gì: giấy cứ ở đó tới khi có người giúp.
/// </summary>
internal sealed class RequestSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, CalendarSystem calendar, VillageStock stock, FriendshipSystem friends, List<IGameEvent> events)
{
    /// <summary>Hai bên quán trước, vướng thì xích ra. Toàn những ô không ai ngồi, xem <see cref="ChoreSystem.SeatsFromCenter"/>.</summary>
    private static readonly Tile[] BoardSpots = [new(2, -1), new(-2, -1), new(3, 0), new(-3, 0), new(2, 1), new(-2, 1)];

    /// <summary>Ô có tấm bảng. Null khi vùng này chưa có quán.</summary>
    public Tile? Board
    {
        get
        {
            if (data.CanBang.LoiNho == null || state.OfVillage.FirstOrDefault(c => data.CongTrinh[c.Loai] is { TuHop: true } def && def.IsFinished(c.DemDaQua)) is not { } stall) return null;
            Tile door = data.CongTrinh[stall.Loai].DoorAt(stall.O);
            foreach (Tile offset in BoardSpots)
                if (new Tile(door.X + offset.X, door.Y + offset.Y) is var t && map.IsWalkable(t) && map.ResourceAt(t) == null) return t;
            return null;
        }
    }

    /// <summary>Những lời nhờ còn chờ người giúp, dán trước đứng trước.</summary>
    public IReadOnlyList<LoiNho> Open => [.. Posted.Where(p => !p.Xong).Select(p => data.LoiNho[p.Id])];

    private IEnumerable<DaDanLoiNho> Posted => game.LoiNhoList.Where(p => p.LangId == state.LangId);

    public Result CheckHelp(LoiNho request) => stock.Has(request.Mon) ? Result.OK : Result.THIEU_VAT_LIEU;

    /// <summary>Chỉ gọi khi <see cref="CheckHelp"/> cho phép.</summary>
    public void Help(LoiNho request)
    {
        stock.Take(request.Mon);
        int index = game.LoiNhoList.FindIndex(p => p.LangId == state.LangId && p.Id == request.Id);
        game.LoiNhoList[index] = game.LoiNhoList[index] with { Xong = true };
        events.Add(new RequestDone(request.Id));
        friends.AddPoints(request.Nguoi, data.CanBang.LoiNho!.Diem);
    }

    /// <summary>
    /// Vài ngày thêm một mảnh giấy, người ít được dán nhất thì trước. Lời nhờ trái mùa thì nằm chờ mùa sau, không chiếm chỗ của lời
    /// nhờ mới. Đã giúp hết những gì nhờ được thì bắt đầu lại một lượt.
    /// </summary>
    public void Morning()
    {
        if (data.CanBang.LoiNho is not { } rules || Board == null || game.Ngay % rules.CachNgay != 0 || Open.Count(InSeason) >= rules.NhieuNhat) return;
        LoiNho[] fitting = [.. data.LoiNho.Values.Where(Fits)];
        if (fitting.All(IsPosted)) game.LoiNhoList.RemoveAll(p => p.LangId == state.LangId && p.Xong);
        if (fitting.Where(r => !IsPosted(r)).OrderBy(r => Posted.Count(p => data.LoiNho[p.Id].Nguoi == r.Nguoi)).ThenBy(r => Dice.Roll(game.Ngay, Dice.NumberOf(r.Id))).FirstOrDefault() is not { } next) return;
        game.LoiNhoList.Add(new DaDanLoiNho(state.LangId, next.Id, Xong: false));
        events.Add(new RequestPosted(next.Id));
    }

    private bool IsPosted(LoiNho request) => Posted.Any(p => p.Id == request.Id);

    private bool InSeason(LoiNho request) => request.Mua?.Contains(calendar.Season) != false;

    /// <summary>Người ấy đang ở vùng này, đúng mùa, và làng đã có công trình làm ra món được nhờ.</summary>
    private bool Fits(LoiNho request) =>
        InSeason(request) && state.DanLangList.Exists(v => v.Loai == request.Nguoi && !v.MoiVe)
        && (request.Can is not { } building || game.VungList.Any(r => r.LangId == state.LangId && r.OfVillage.Any(c => c.Loai == building && data.CongTrinh[building].IsFinished(c.DemDaQua))));
}
