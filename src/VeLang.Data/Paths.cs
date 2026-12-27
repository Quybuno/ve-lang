namespace VeLang.Data;

/// <summary>Đường đi bốn hướng trên lưới ô.</summary>
public static class Paths
{
    /// <summary>Bốn ô kề, theo thứ tự ưu tiên khi nhiều đường bằng nhau: lên, phải, xuống, trái.</summary>
    public static IEnumerable<Tile> Neighbors(Tile t)
    {
        yield return t with { Y = t.Y - 1 };
        yield return t with { X = t.X + 1 };
        yield return t with { Y = t.Y + 1 };
        yield return t with { X = t.X - 1 };
    }

    /// <summary>Số bước ngắn nhất từ một ô tới mọi ô đi tới được, rỗng nếu chính ô đó không đi được.</summary>
    public static IReadOnlyDictionary<Tile, int> DistancesFrom(Tile start, Func<Tile, bool> walkable)
    {
        Dictionary<Tile, int> steps = [];
        if (!walkable(start)) return steps;
        steps[start] = 0;
        Queue<Tile> queue = new([start]);
        while (queue.TryDequeue(out Tile t))
            foreach (Tile next in Neighbors(t))
                if (walkable(next) && steps.TryAdd(next, steps[t] + 1)) queue.Enqueue(next);
        return steps;
    }

    /// <summary>
    /// Số bước ngắn nhất từ mọi ô tới một ô đích, -1 là không tới được. Đích không cần đi được, như gốc cây phải đứng cạnh mới chặt.
    /// Giống <see cref="DistancesFrom"/> nhưng dùng mảng, cho lúc nhiều người cùng tìm đường.
    /// </summary>
    public static int[,] StepsTo(Tile goal, int cols, int rows, Func<Tile, bool> walkable)
    {
        int[,] steps = new int[cols, rows];
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                steps[x, y] = -1;
        Tile[] queue = new Tile[cols * rows + 1];
        (int head, int tail) = (0, 1);
        (queue[0], steps[goal.X, goal.Y]) = (goal, 0);

        void Reach(Tile next, int step)
        {
            if (!walkable(next) || steps[next.X, next.Y] >= 0) return;
            steps[next.X, next.Y] = step;
            queue[tail++] = next;
        }

        while (head < tail)
        {
            Tile t = queue[head++];
            int step = steps[t.X, t.Y] + 1;
            Reach(new Tile(t.X, t.Y - 1), step);
            Reach(new Tile(t.X + 1, t.Y), step);
            Reach(new Tile(t.X, t.Y + 1), step);
            Reach(new Tile(t.X - 1, t.Y), step);
        }
        return steps;
    }
}
