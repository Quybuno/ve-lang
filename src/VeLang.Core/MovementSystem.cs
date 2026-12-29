using VeLang.Data;

namespace VeLang.Core;

/// <summary>Người chơi đi 8 hướng và va chạm với ô không đi được.</summary>
internal sealed class MovementSystem(GameData data, TrangThaiNguoiChoi player, VillageMap map)
{
    /// <summary>Đi nhanh gấp mấy lần lúc bình thường, tùy bụng đói hay no.</summary>
    public Func<double> Pace { get; set; } = () => 1;

    // Sai số cho phép khi hộp nằm sát mép ô, để số thực làm tròn lệch không bị tính là chồng lên ô bên cạnh.
    private const double Epsilon = 1e-9;

    private readonly double _halfWidth = data.CanBang.NguoiChoi.HopChan.Width / 2;
    private readonly double _halfHeight = data.CanBang.NguoiChoi.HopChan.Height / 2;
    private readonly double _stepLength = data.CanBang.NguoiChoi.TocDo / data.CanBang.BuocMoiGiay;

    public void Step(MoveInput move)
    {
        int dx = Math.Sign(move.Dx), dy = Math.Sign(move.Dy);
        if (dx == 0 && dy == 0) return;

        player.Huong = Facing(player.Huong, dx, dy);
        double length = _stepLength * map.SpeedAt(StandingTile()) * Pace() * (move.Khe ? data.CanBang.San?.DiKhe ?? 1 : 1);
        if (dx != 0 && dy != 0) length /= Math.Sqrt(2);

        // Trục x trước, trục y sau: trục bị chặn không cản trục kia, nên trượt được dọc tường.
        if (dx != 0)
            player.X = Slide(player.X, dx, length, _halfWidth, Span(player.Y, _halfHeight), (x, y) => new Tile(x, y));
        if (dy != 0)
            player.Y = Slide(player.Y, dy, length, _halfHeight, Span(player.X, _halfWidth), (y, x) => new Tile(x, y));
    }

    /// <summary>Ô chứa tâm hộp va chạm của người chơi.</summary>
    public Tile StandingTile() => new((int)Math.Floor(player.X), (int)Math.Floor(player.Y));

    /// <summary>Ô ngay trước mặt người chơi, có thể nằm ngoài bản đồ.</summary>
    public Tile FacedTile()
    {
        Tile t = StandingTile();
        return player.Huong switch
        {
            Huong.Len => t with { Y = t.Y - 1 },
            Huong.Phai => t with { X = t.X + 1 },
            Huong.Xuong => t with { Y = t.Y + 1 },
            _ => t with { X = t.X - 1 },
        };
    }

    /// <summary>Mọi ô mà hộp va chạm của người chơi đang chạm.</summary>
    public IEnumerable<Tile> TouchedTiles()
    {
        (int left, int right) = Span(player.X, _halfWidth);
        (int top, int bottom) = Span(player.Y, _halfHeight);
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                yield return new Tile(x, y);
    }

    /// <summary>Dịch tâm hộp dọc một trục, dừng sát mép ô đầu tiên bị chặn.</summary>
    private double Slide(double center, int direction, double length, double half, (int First, int Last) across, Func<int, int, Tile> tile)
    {
        double target = center + direction * length;
        (int First, int Last) from = Span(center, half), to = Span(target, half);
        int next = direction > 0 ? from.Last + 1 : from.First - 1;
        int end = direction > 0 ? to.Last : to.First;
        for (int i = next; direction > 0 ? i <= end : i >= end; i += direction)
            for (int j = across.First; j <= across.Last; j++)
                if (!map.IsWalkable(tile(i, j)))
                    return direction > 0 ? i - half : i + 1 + half;
        return target;
    }

    private static (int First, int Last) Span(double center, double half) =>
        ((int)Math.Floor(center - half + Epsilon), (int)Math.Ceiling(center + half - Epsilon) - 1);

    /// <summary>Đi chéo thì giữ hướng đang quay nếu còn đúng một trong hai trục, để hình không giật.</summary>
    private static Huong Facing(Huong current, int dx, int dy)
    {
        Huong? horizontal = dx == 0 ? null : dx > 0 ? Huong.Phai : Huong.Trai;
        Huong? vertical = dy == 0 ? null : dy > 0 ? Huong.Xuong : Huong.Len;
        return current == horizontal || current == vertical ? current : horizontal ?? vertical ?? current;
    }
}
