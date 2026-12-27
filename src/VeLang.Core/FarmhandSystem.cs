using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Việc ruộng của dân làng, mục 7.2 của MILESTONE_3_PLAN.md: tưới từng ô cây cạn, gặt từng ô đã chín. Không gieo, vì trồng gì là
/// việc người chơi chọn. Không giữ trạng thái riêng: ô nào cần làm thì nhìn ruộng là biết.
/// </summary>
internal sealed class FarmhandSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, FieldSystem fields)
{
    /// <summary>Việc cần làm ở ô này, <c>gat</c> hoặc <c>tuoi</c>. Null nếu không có gì, hoặc người chơi đang làm dở ở đó.</summary>
    public string? WorkAt(Tile t) =>
        IsTaken(t) || game.IsOnPlot(data, state, t) ? null
        : fields.CanHarvest(t) ? RuleIds.Gat
        : fields.CanWater(t) ? RuleIds.Tuoi
        : null;

    /// <summary>Ô gần nhất cần làm, tính theo đường đi. Null nếu ruộng đã xong hết.</summary>
    public Tile? NextTile(Tile from)
    {
        if (WorkAt(from) != null) return from;
        Tile[] tiles = [.. state.RuongList.Select(c => c.O).Where(t => WorkAt(t) != null)];
        if (tiles.Length == 0) return null;
        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(from, map.IsWalkable);
        return tiles.Where(steps.ContainsKey).OrderBy(t => steps[t]).ThenBy(t => t.Y).ThenBy(t => t.X).Select(t => (Tile?)t).FirstOrDefault();
    }

    /// <summary>Làm xong việc ở ô đang đứng.</summary>
    public void Work(Tile t)
    {
        switch (WorkAt(t))
        {
            case RuleIds.Gat: fields.Harvest(t); break;
            case RuleIds.Tuoi: fields.WaterOnly(t); break;
        }
    }

    private bool IsTaken(Tile t) => IsWorkingAt(game.NguoiChoi, t) || game.BanChoiList.Exists(b => IsWorkingAt(b.Than, t));

    private bool IsWorkingAt(TrangThaiNguoiChoi person, Tile t) =>
        person.DangLam?.O == t && person.LangId == state.LangId && person.VungId == state.VungId;
}
