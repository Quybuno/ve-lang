using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một món làm được ở bàn trước mặt.</summary>
/// <param name="IsReady">Kho đủ nguyên liệu.</param>
/// <param name="IsOwned">Công cụ đã có rồi, không làm nữa.</param>
public sealed record CraftChoice(DoNghe Made, bool IsReady, bool IsOwned);

/// <summary>Làm đồ ở bàn: hàng lấy thẳng trong kho làng, làm xong liền.</summary>
internal sealed class CraftSystem(GameData data, GameState game, VillageStock stock, BagSystem bag, List<IGameEvent> events)
{
    public IReadOnlyList<CraftChoice> Choices(CongTrinh bench) =>
        [.. bench.LamDo!.Select(id => data.DoNghe[id]).Select(made => new CraftChoice(made, HasGoods(made), IsOwned(made)))];

    public Result Check(string id, CongTrinh bench)
    {
        if (!bench.LamDo!.Contains(id)) return Result.KHONG_CO_GI;
        DoNghe made = data.DoNghe[id];
        return IsOwned(made) ? Result.KHONG_CO_GI
            : !HasGoods(made) ? Result.THIEU_NGUYEN_LIEU
            : made.Mon is { } item && bag.RoomFor(item) == 0 ? Result.TUI_DAY
            : Result.OK;
    }

    /// <summary>Chỉ gọi khi <see cref="Check"/> cho phép.</summary>
    public void Make(string id)
    {
        DoNghe made = data.DoNghe[id];
        stock.Take(made.Vao);
        if (made.CongCu is { } tool) game.CongCuList.Add(tool);
        else bag.Add(made.Mon!, 1);
        events.Add(new GearMade(id));
    }

    private bool IsOwned(DoNghe made) => made.CongCu is { } tool && game.CongCuList.Contains(tool);

    private bool HasGoods(DoNghe made) => made.Vao.All(need => stock.InStock(need.Key) >= need.Value);
}
