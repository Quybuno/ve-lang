using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Tay chân của một người trong một vùng: đi lại, túi và mọi việc của phím E. Người chơi và người chơi máy dùng chung lớp
/// này, nên người chơi máy làm được gì và không làm được gì đều giống hệt người chơi.
/// </summary>
internal sealed class Hands
{
    /// <param name="companions">Đây là một người chơi máy: thời gian làm và công cụ lấy ở đây. Null là người chơi.</param>
    public Hands(GameData data, GameState game, Region region, TrangThaiNguoiChoi player, CalendarSystem calendar, HelpSystem help, IReadOnlyList<Region> all, List<IGameEvent> events, BanChoi? companions = null)
    {
        TrangThaiVung state = region.State;
        VillageMap map = region.Map;
        Bag = new BagSystem(data, player, events);
        Movement = new MovementSystem(data, player, map);
        Storage = new StorageSystem(data, game, player, state, map, Bag, help, events);
        Fields = new FieldSystem(data, player, state, map, Storage, Bag, calendar);
        Drying = new DryingSystem(player, state, map, Storage, calendar);
        Resources = new ResourceSystem(data, game, state, map, region.Access, Storage, calendar);
        Survival = new SurvivalSystem(data, game, player, state, map, Movement, region.Stock, calendar, events);
        Movement.Pace = () => Survival.WalkFactor;
        Fishing = new FishingSystem(data, game, player, state, map, Movement, Storage, calendar, events, keepsBook: companions == null);
        TalkSystem talk = new(data, game, state, Bag, region.Villagers, new FriendshipSystem(data, game, events), region.Festivals, region.Requests, region.Conditions, region.Living, events);
        Rods = new RodSystem(data, game, player, region.Stock, talk, events);
        Actions = new ActionSystem(data, player, state, map, Movement, Survival, Storage, region.Ways, Resources, new RuinSystem(game, state, map, Movement, Storage, events), Fields, Drying,
            region.Animals, region.Workshops, region.Hauls, new TradeSystem(data, game, state, map, calendar, region.Stock, Bag, all, region.Living, events), talk, region.Requests, region.SharedHarvest,
            Fishing, new ToolBox(data, game, companions?.CongCu), events, companions?.GiayLam,
            wild: companions == null ? region.Wild : null,
            isNeighbours: t => companions == null && game.IsOnPlot(data, state, t),
            hasHome: () => all.Any(r => r.State.CongTrinhList.Any(c => c.Chu == null && data.CongTrinh[c.Loai] is { ChoNgu: true } def && def.IsFinished(c.DemDaQua))),
            living: region.Living,
            town: region.Town,
            stock: region.Stock);
    }

    public BagSystem Bag { get; }
    public RodSystem Rods { get; }
    public MovementSystem Movement { get; }
    public StorageSystem Storage { get; }
    public FieldSystem Fields { get; }
    public DryingSystem Drying { get; }
    public ResourceSystem Resources { get; }
    public SurvivalSystem Survival { get; }
    public FishingSystem Fishing { get; }
    public ActionSystem Actions { get; }
}
