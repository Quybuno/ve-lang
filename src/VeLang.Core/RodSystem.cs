using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một cần câu nhìn từ sổ cá.</summary>
/// <param name="Left">Độ bền còn lại.</param>
/// <param name="RepairXu">Giá sửa lúc này bằng xu, 0 khi chưa mòn.</param>
public sealed record RodView(string ToolId, CanCau Rod, bool Owned, int Left, int RepairXu, IReadOnlyDictionary<string, int> RepairGoods);

/// <summary>Mua và sửa cần câu, luật ở <c>docs/CAU_CA.md</c> mục 3.11.</summary>
internal sealed class RodSystem(GameData data, GameState game, TrangThaiNguoiChoi player, VillageStock stock, TalkSystem talk, List<IGameEvent> events)
{
    /// <summary>Đứng cách người bán chừng này ô là mua được.</summary>
    private const int Reach = 2;

    public static int WearOf(GameState game, string tool) => game.CanMonList.Find(c => c.Can == tool)?.Mon ?? 0;

    public static void SetWear(GameState game, string tool, int wear)
    {
        game.CanMonList.RemoveAll(c => c.Can == tool);
        if (wear > 0) game.CanMonList.Add(new CanMon(tool, wear));
    }

    public IReadOnlyList<RodView> Views => [.. data.CongCu.Values.Where(t => t.Cau != null).OrderBy(t => t.Cau!.Tam).Select(View)];

    private RodView View(CongCu tool)
    {
        CanCau rod = tool.Cau!;
        int wear = WearOf(game, tool.Id);
        int Part(int full) => rod.Ben == 0 ? 0 : (full * wear + rod.Ben - 1) / rod.Ben;
        return new RodView(tool.Id, rod, game.CongCuList.Contains(tool.Id), rod.Ben - wear, Part(rod.Sua?.Xu ?? 0),
            (rod.Sua?.Do ?? new Dictionary<string, int>()).ToDictionary(g => g.Key, g => Part(g.Value)));
    }

    private bool Near(string seller, Tile at)
    {
        for (int dy = -Reach; dy <= Reach; dy++)
            for (int dx = -Reach; dx <= Reach; dx++)
                if (talk.PersonAt(new Tile(at.X + dx, at.Y + dy))?.Loai == seller) return true;
        return false;
    }

    public Result Check(BuyRod command, Tile at)
    {
        if (data.CongCu.GetValueOrDefault(command.ToolId)?.Cau is not { Mua: { } price } || game.CongCuList.Contains(command.ToolId)) return Result.KHONG_CO_GI;
        if (game.SoCaList.Count < price.SoLoai || !Near(price.Cua, at)) return Result.KHONG_CO_GI;
        if (game.Xu < price.Xu) return Result.THIEU_XU;
        return price.Do is { } goods && !stock.Has(goods) ? Result.THIEU_VAT_LIEU : Result.OK;
    }

    public Result Check(RepairRod command, Tile at)
    {
        if (data.CongCu.GetValueOrDefault(command.ToolId) is not { Cau: { Mua: var price } rod } tool || !game.CongCuList.Contains(tool.Id)) return Result.KHONG_CO_GI;
        if (rod.Sua == null || WearOf(game, tool.Id) == 0) return Result.KHONG_CO_GI;
        RodView view = View(tool);
        if (command.WithGoods) return stock.Has(view.RepairGoods) ? Result.OK : Result.THIEU_VAT_LIEU;
        // Cần được cho thì không ai bán, người sửa vẫn là người bán cần.
        string? seller = price?.Cua ?? data.CongCu.Values.Select(t => t.Cau?.Mua?.Cua).FirstOrDefault(c => c != null);
        if (seller == null || !Near(seller, at)) return Result.KHONG_CO_GI;
        return game.Xu < view.RepairXu ? Result.THIEU_XU : Result.OK;
    }

    /// <summary>Chỉ gọi khi <see cref="Check(BuyRod, Tile)"/> cho phép.</summary>
    public void Execute(BuyRod command)
    {
        MuaCan price = data.CongCu[command.ToolId].Cau!.Mua!;
        Pay(price.Xu);
        if (price.Do is { } goods) stock.Take(goods);
        game.CongCuList.Add(command.ToolId);
        events.Add(new RodBought(command.ToolId));
    }

    /// <summary>Chỉ gọi khi <see cref="Check(RepairRod, Tile)"/> cho phép.</summary>
    public void Execute(RepairRod command)
    {
        RodView view = View(data.CongCu[command.ToolId]);
        if (command.WithGoods) stock.Take(view.RepairGoods);
        else Pay(view.RepairXu);
        SetWear(game, command.ToolId, 0);
        events.Add(new RodRepaired(command.ToolId));
    }

    private void Pay(int amount)
    {
        game.Xu -= amount;
        events.Add(new MoneyChanged(game.Xu));
    }
}
