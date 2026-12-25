using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Một vùng đang chạy: trạng thái, bản đồ và các hệ thống của riêng nó. Vùng nào cũng chạy đủ mọi bước dù người chơi
/// đang ở đâu, để kết quả không phụ thuộc chỗ đứng của người chơi.
/// </summary>
internal sealed class Region
{
    private readonly FieldSystem _fields;
    private readonly ResourceSystem _resources;
    private readonly DryingSystem _drying;

    public Region(GameData data, GameState game, TrangThaiVung state, TimeSystem time, CalendarSystem calendar, LevelSystem levels, HelpSystem help, BagSystem bag, IReadOnlyList<Region> all, List<IGameEvent> events)
    {
        State = state;
        Map = new VillageMap(data, state);
        Movement = new MovementSystem(data, game.NguoiChoi, Map);
        Storage = new StorageSystem(data, game, state, Map, bag, help, events);
        AccessSystem access = new(data, state, Map);
        _fields = new FieldSystem(data, game.NguoiChoi, state, Map, Storage, bag, calendar);
        _drying = new DryingSystem(game.NguoiChoi, state, Map, Storage, calendar);
        _resources = new ResourceSystem(game, state, Map, access, Storage, calendar);
        Animals = new AnimalSystem(data, game, state, Map, Storage, events);
        HaulSystem hauls = new(data, state, Map, Storage);
        Stock = new VillageStock(data, state, all);
        Villagers = new VillagerSystem(data, game, state, Map, time, Storage, Animals, hauls, events);
        TalkSystem talk = new(data, game, state, calendar, bag, Villagers);
        TradeSystem trade = new(data, game, state, calendar, Stock, bag, all, events);
        Actions = new ActionSystem(data, game.NguoiChoi, Map, Movement, Storage, _resources, new RuinSystem(game, state, Map, Movement, Storage, events), _fields, _drying, Animals, hauls, trade, talk, events);
        Buildings = new BuildingSystem(data, game, state, Map, access, Movement, Stock, levels, help, Villagers, events);
    }

    public TrangThaiVung State { get; }
    public VillageMap Map { get; }
    public StorageSystem Storage { get; }
    public VillageStock Stock { get; }
    public AnimalSystem Animals { get; }
    public VillagerSystem Villagers { get; }

    // Ba hệ thống dưới đây làm theo lệnh của người chơi, nên chỉ dùng ở vùng người chơi đang đứng.
    public MovementSystem Movement { get; }
    public ActionSystem Actions { get; }
    public BuildingSystem Buildings { get; }

    /// <summary>Các việc 2 tới 5 của một đêm, mục 2.5 của MILESTONE_1_PLAN.md, rồi cây cỏ mọc lại ở chỗ còn trống.</summary>
    public void Night()
    {
        Villagers.Night();
        _drying.Night();   // trước khi công trình cao thêm: sân vừa xong đêm nay thì ngày qua chưa phơi được gì
        Buildings.Night();
        _fields.Night();
        Animals.Night();
        _resources.Night();
    }
}
