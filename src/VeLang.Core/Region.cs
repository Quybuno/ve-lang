using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Một vùng đang chạy: trạng thái, bản đồ và các hệ thống của riêng nó. Vùng nào cũng chạy đủ mọi bước dù người chơi
/// đang ở đâu, để kết quả không phụ thuộc chỗ đứng của người chơi.
/// </summary>
internal sealed class Region
{
    private readonly Hands _player;
    private readonly ChoreSystem _chores;

    public Region(GameData data, GameState game, TrangThaiVung state, TimeSystem time, CalendarSystem calendar, LevelSystem levels, HelpSystem help, BagSystem bag, IReadOnlyList<Region> all, LivingVillageSystem living, TownSystem town, List<IGameEvent> events)
    {
        State = state;
        Living = living;
        Map = new VillageMap(data, game, state);
        Storage = new StorageSystem(data, game, game.NguoiChoi, state, Map, bag, help, events);
        Access = new AccessSystem(data, state, Map);
        Ways = new WaySystem(data, state, levels);
        Animals = new AnimalSystem(data, game, state, Map, calendar, Storage, events);
        Hauls = new HaulSystem(data, game, state, Map, Storage, help);
        Stock = new VillageStock(data, game, state, all);
        Workshops = new WorkshopSystem(data, state, Map, Storage, Stock, calendar, events);
        ChoreSystem chores = new(data, game, state, Map, Storage, Animals, Workshops);
        _chores = chores;
        Festivals = new FestivalSystem(data, game, state, Map, time, Storage, Stock, chores, events);
        FriendshipSystem friends = new(data, game, events);
        Requests = new RequestSystem(data, game, state, Map, calendar, Stock, friends, events);
        Conditions = new ConditionSystem(data, game, state, calendar, friends, Festivals);
        Signs = new SignSystem(data, game, state, calendar, Conditions);
        FieldSystem fields = new(data, game.NguoiChoi, state, Map, Storage, bag, calendar);
        FarmhandSystem farm = new(data, game, state, Map, fields);
        SharedHarvest = new SharedHarvestSystem(data, game, state, time, calendar, fields, farm, chores, Stock, Festivals, friends, events);
        Villagers = new VillagerSystem(data, game, state, Map, time, calendar, Storage, Animals, Workshops, Hauls, farm, SharedHarvest, chores, Festivals, friends, living, events);
        Stories = new StorySystem(data, game, state, chores, Villagers, Festivals, Conditions, events);
        Wild = new WildSystem(data, game, game.NguoiChoi, state, Map, Storage, bag, events);
        Crafting = new CraftSystem(data, game, Stock, bag, events);
        Town = town;
        _player = new Hands(data, game, this, game.NguoiChoi, calendar, help, all, events);
        Buildings = new BuildingSystem(data, game, state, Map, Access, Movement, Stock, levels, help, Villagers, events);
    }

    public TrangThaiVung State { get; }
    public LivingVillageSystem Living { get; }
    public TownSystem Town { get; }
    public VillageMap Map { get; }
    public WildSystem Wild { get; }
    internal FishingSystem Fishing => _player.Fishing;
    internal RodSystem Rods => _player.Rods;
    public CraftSystem Crafting { get; }
    public StorageSystem Storage { get; }
    public AccessSystem Access { get; }
    public WaySystem Ways { get; }
    public VillageStock Stock { get; }
    public AnimalSystem Animals { get; }
    public WorkshopSystem Workshops { get; }
    public HaulSystem Hauls { get; }
    public VillagerSystem Villagers { get; }
    public FestivalSystem Festivals { get; }
    public RequestSystem Requests { get; }
    public ConditionSystem Conditions { get; }
    public SharedHarvestSystem SharedHarvest { get; }
    public StorySystem Stories { get; }

    public SignSystem Signs { get; }

    // Các hệ thống dưới đây làm theo lệnh của người chơi, nên chỉ dùng ở vùng người chơi đang đứng.
    public MovementSystem Movement => _player.Movement;
    public ActionSystem Actions => _player.Actions;
    public SurvivalSystem Survival => _player.Survival;
    public BuildingSystem Buildings { get; }

    /// <summary>Ruộng của vùng, nhìn từ tay người chơi: gieo được hay không là tùy hạt trong túi họ.</summary>
    public FieldSystem Fields => _player.Fields;

    /// <summary>Chỗ cả làng hay tụ.</summary>
    public Tile GatheringPlace => _chores.GatheringPlace;

    public Tile? GrowOldest(Func<Tile, bool> isBusy) => _player.Resources.GrowOldest(isBusy);

    /// <summary>Sáng đầu của mùa mới.</summary>
    public void ChangeSeason()
    {
        Map.Refresh();
        _player.Fields.ChangeSeason();
    }

    /// <summary>Các việc 2 tới 5 của một đêm, mục 2.5 của MILESTONE_1_PLAN.md, rồi cây cỏ mọc lại ở chỗ còn trống.</summary>
    public void Night()
    {
        Wild.Night();
        Villagers.Night();
        _player.Drying.Night();   // trước khi công trình cao thêm: sân vừa xong đêm nay thì ngày qua chưa phơi được gì
        Buildings.Night();
        _player.Fields.Night();
        Animals.Night();
        Workshops.Night();
        _player.Resources.Night();
        State.BongMatList.Clear();
    }
}
