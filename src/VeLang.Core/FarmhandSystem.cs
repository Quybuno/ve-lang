using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Việc ruộng của dân làng, mục 7.2 của MILESTONE_3_PLAN.md: tưới từng ô cây cạn, gặt từng ô đã chín. Không gieo, vì trồng gì là
/// việc người chơi chọn. Không giữ trạng thái riêng: ô nào cần làm thì nhìn ruộng là biết.
/// </summary>
internal sealed class FarmhandSystem(GameData data, GameState game, TrangThaiVung state, VillageMap map, FieldSystem fields)
{
    /// <summary>Việc cần làm ở ô này: <c>gat</c>, <c>tuoi</c>, hoặc một việc chăm không cần con vật. Null nếu không có gì, hoặc người chơi đang làm dở ở đó.</summary>
    public string? WorkAt(Tile t) =>
        IsTaken(t) || game.IsOnPlot(data, state, t) ? null
        : fields.CanHarvest(t) ? RuleIds.Gat
        : fields.CanWater(t) ? RuleIds.Tuoi
        : fields.CareAt(t) is { CanVat: null } care ? care.Viec
        : null;

    /// <summary>Ô gần nhất đang chờ lùa con vật ra, như thả vịt vào ruộng lúa. Null nếu không có. Đây là việc của người trông vật nuôi.</summary>
    public Tile? HerdingTile(Tile from)
    {
        Tile[] tiles = [.. state.RuongList.Select(c => c.O).Where(NeedsHerd)];
        if (tiles.Length == 0 || NeedsHerd(from)) return tiles.Length == 0 ? null : from;
        IReadOnlyDictionary<Tile, int> steps = Paths.DistancesFrom(from, map.IsWalkable);
        return tiles.Where(steps.ContainsKey).OrderBy(t => steps[t]).ThenBy(t => t.Y).ThenBy(t => t.X).Select(t => (Tile?)t).FirstOrDefault();
    }

    public void Herd(Tile t)
    {
        if (NeedsHerd(t)) fields.Tend(t, fields.CareAt(t)!.Viec);
    }

    private bool NeedsHerd(Tile t) => fields.CareAt(t) is { CanVat: not null } && !IsTaken(t) && !game.IsOnPlot(data, state, t);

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
            case { } care: fields.Tend(t, care); break;
        }
    }

    private bool IsTaken(Tile t) => IsWorkingAt(game.NguoiChoi, t) || game.BanChoiList.Exists(b => IsWorkingAt(b.Than, t));

    private bool IsWorkingAt(TrangThaiNguoiChoi person, Tile t) =>
        person.DangLam?.O == t && person.LangId == state.LangId && person.VungId == state.VungId;
}
