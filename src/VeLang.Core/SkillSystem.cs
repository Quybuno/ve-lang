using VeLang.Data;

namespace VeLang.Core;

/// <summary>Tay nghề: làm việc nào nhiều thì việc ấy nhanh và đỡ tốn sức hơn. Chỉ người chơi có.</summary>
public static class Skills
{
    public static int Count(TrangThaiNguoiChoi player, string skill) => player.TayNgheList.Find(s => s.Mon == skill)?.So ?? 0;

    public static int LevelOf(GameData data, TrangThaiNguoiChoi player, string skill) => data.TayNghe[skill].Bac.Count(need => Count(player, skill) >= need);

    /// <summary>Thời gian và sức của việc này còn lại mấy phần.</summary>
    public static double Factor(GameData data, TrangThaiNguoiChoi player, string action)
    {
        double forged = Forged(data, player, action);
        if (player.TayNgheList.Count == 0) return forged;
        string key = $"{RuleIds.Viec}.{action}";
        return data.TayNghe.Values.FirstOrDefault(s => s.Viec.Contains(key)) is { } skill ? forged * (1 - LevelOf(data, player, skill.Id) * skill.Giam) : forged;
    }

    /// <summary>Công cụ đã rèn lại thì việc của nó còn chừng này phần.</summary>
    private static double Forged(GameData data, TrangThaiNguoiChoi player, string action)
    {
        if (player.RenList.Count == 0 || data.PhoCho is not { } town
            || (data.TaiNguyen.Values.FirstOrDefault(r => r.Viec == action)?.CanCongCu ?? data.CanBang.CanCongCu.GetValueOrDefault(action)) is not { } tool) return 1;
        return 1 - town.Ren.Giam * (player.RenList.Find(s => s.Mon == tool)?.So ?? 0);
    }

    /// <summary>Khóa của việc vừa làm, cùng cách gọi với sổ việc. Null nếu sự kiện này không phải một việc.</summary>
    internal static string? KeyOf(IGameEvent e) => e switch
    {
        ActionDone done => $"{RuleIds.Viec}.{done.ActionId}",
        FishCaught => RuleIds.CauCa,
        GearMade => RuleIds.LamDo,
        ArrowShot { Hit: true } => RuleIds.BanTen,
        _ => null,
    };
}
