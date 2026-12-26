using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Tay chân của một người trong một vùng: đi lại, túi và mọi việc của phím E. Người chơi và người chơi máy dùng chung lớp
/// này, nên người chơi máy làm được gì và không làm được gì đều giống hệt người chơi.
/// </summary>
internal sealed class Hands
{
    /// <param name="ownSeconds">Mỗi việc mất mấy giây, thay cho <c>giay_lam</c> chung.</param>
    public Hands(GameData data, GameState game, Region region, TrangThaiNguoiChoi player, CalendarSystem calendar, HelpSystem help, IReadOnlyList<Region> all, List<IGameEvent> events, IReadOnlyDictionary<string, double>? ownSeconds = null)
    {
        TrangThaiVung state = region.State;
        VillageMap map = region.Map;
        Bag = new BagSystem(data, player, events);
        Movement = new MovementSystem(data, player, map);
        Storage = new StorageSystem(data, game, player, state, map, Bag, help, events);
        Fields = new FieldSystem(data, player, state, map, Storage, Bag, calendar);
        Drying = new DryingSystem(player, state, map, Storage, calendar);
        Resources = new ResourceSystem(game, state, map, region.Access, Storage, calendar);
        Actions = new ActionSystem(data, player, map, Movement, Storage, Resources, new RuinSystem(game, state, map, Movement, Storage, events), Fields, Drying,
            region.Animals, region.Hauls, new TradeSystem(data, game, state, calendar, region.Stock, Bag, all, events), new TalkSystem(data, game, state, calendar, Bag, region.Villagers), events, ownSeconds);
    }

    public BagSystem Bag { get; }
    public MovementSystem Movement { get; }
    public StorageSystem Storage { get; }
    public FieldSystem Fields { get; }
    public DryingSystem Drying { get; }
    public ResourceSystem Resources { get; }
    public ActionSystem Actions { get; }
}
