using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Câu cá, mục 3 của MILESTONE_3_PLAN.md: thả câu, chờ phao chìm, giật cần. Bấm sớm hay bấm trượt thì chỉ mất con cá đó và
/// câu được thả lại ngay.
/// </summary>
internal sealed class FishingSystem(
    GameData data, GameState game, TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, MovementSystem movement, StorageSystem storage, CalendarSystem calendar, List<IGameEvent> events)
{
    public bool IsWater(Tile t) => map.Contains(t) && map.GroundAt(t).Cau;

    /// <summary>Thả câu được, chưa xét có cần câu hay không.</summary>
    public bool CanCast(Tile t) => IsWater(t) && !HandIsInTheWay && Biting(t).Any();

    /// <summary>Tay đang ôm thứ không phải cá, hoặc đã đầy cá.</summary>
    public bool HandIsInTheWay => player.Tay is { } hand && !(data.IsFish(hand.Mon) && storage.RoomInHand(hand.Mon) > 0);

    /// <summary>
    /// Con nào cắn và chờ bao lâu đã định ngay lúc thả, tính từ ngày, vùng, ô và số lần thả trong ngày.
    /// Chỉ gọi khi <see cref="CanCast"/>, hoặc để thả lại khi đang câu.
    /// </summary>
    public void Cast(Tile t)
    {
        player.SoLanCau++;
        double Roll(int what) => Dice.Roll(game.Ngay, Dice.NumberOf(state.VungId), t.X, t.Y, player.SoLanCau, what);

        Ca[] fish = [.. Biting(t)];
        double left = Roll(1) * fish.Sum(f => f.HeSo);
        string caught = fish.First(f => (left -= f.HeSo) < 0).Mon;
        IReadOnlyList<double> wait = data.CanBang.CauCa.GiayCho;
        player.CauCa = new CauCa(t, caught, Steps(wait[0] + Roll(2) * (wait[1] - wait[0])));
        events.Add(new LineCast(t));
    }

    /// <summary>Phao chìm rồi thì được cá, chưa chìm thì thả lại.</summary>
    public void Pull()
    {
        CauCa line = player.CauCa!;
        if (!line.IsBiting())
        {
            Cast(line.O);
            return;
        }
        player.CauCa = null;
        storage.TakeInHand(line.Mon, movement.StandingTile());
        events.Add(new FishCaught(line.Mon, line.O));
    }

    /// <summary>Một bước của lõi. Đi khỏi chỗ thì thu câu.</summary>
    public void Step(MoveInput move)
    {
        if (player.CauCa is not { } line) return;
        if (move != default)
        {
            Stop();
            return;
        }
        player.CauCa = line = line with { Cho = line.Cho - 1 };
        if (line.Cho == 0) events.Add(new FishBit(line.O));
        else if (line.Cho <= -Steps(data.CanBang.CauCa.GiayCan)) Cast(line.O);
    }

    public void Stop() => player.CauCa = null;

    /// <summary>Các loài đang ăn mồi lúc này ở ô nước này.</summary>
    private IEnumerable<Ca> Biting(Tile t) => data.Ca.Where(f => f.Bites(map.GroundAt(t).Id, calendar.Season, data.CanBang.TimeAt(game.BuocTrongNgay), calendar.IsRaining));

    private int Steps(double seconds) => Math.Max(1, (int)Math.Round(seconds * data.CanBang.BuocMoiGiay));
}
