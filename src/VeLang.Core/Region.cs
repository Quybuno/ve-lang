using VeLang.Data;

namespace VeLang.Core;

/// <summary>
/// Một vùng đang chạy: trạng thái, bản đồ và các hệ thống của riêng nó. Vùng nào cũng chạy đủ mọi bước dù người chơi
/// đang ở đâu, để kết quả không phụ thuộc chỗ đứng của người chơi.
/// </summary>
internal sealed class Region
{
    private readonly FieldSystem _fields;
    private readonly AnimalSystem _animals;
    private readonly ResourceSystem _resources;

    public Region(GameData data, GameState game, TrangThaiVung state, TimeSystem time, WeatherSystem weather, BagSystem bag, IReadOnlyList<Region> all, List<IGameEvent> events)
    {
        State = state;
        Map = new VillageMap(data, state);
        Movement = new MovementSystem(data, game.NguoiChoi, Map);
        Storage = new StorageSystem(data, game, state, Map, bag, events);
        AccessSystem access = new(data, state, Map);
        _fields = new FieldSystem(data, state, Map, Storage, bag, weather);
        _resources = new ResourceSystem(game, state, Map, access, Storage, weather);
        _animals = new AnimalSystem(data, state, Map, Storage);
        HaulSystem hauls = new(data, state, Map, Storage);
        Actions = new ActionSystem(data, game.NguoiChoi, Map, Movement, Storage, _resources, new RuinSystem(game, state, Map, Movement, Storage, events), _fields, _animals, hauls, events);
        Villagers = new VillagerSystem(data, game, state, Map, time, Storage, hauls, events);
        Buildings = new BuildingSystem(data, game, state, Map, access, Movement, new VillageStock(data, state, all), Villagers, events);
    }

    public TrangThaiVung State { get; }
    public VillageMap Map { get; }
    public StorageSystem Storage { get; }
    public VillagerSystem Villagers { get; }

    // Ba hệ thống dưới đây làm theo lệnh của người chơi, nên chỉ dùng ở vùng người chơi đang đứng.
    public MovementSystem Movement { get; }
    public ActionSystem Actions { get; }
    public BuildingSystem Buildings { get; }

    /// <summary>Các việc 2 tới 5 của một đêm, mục 2.5 của MILESTONE_1_PLAN.md, rồi cây cỏ mọc lại ở chỗ còn trống.</summary>
    public void Night()
    {
        Villagers.Night();
        Buildings.Night();
        _fields.Night();
        _animals.Night();
        _resources.Night();
    }
}
