using VeLang.Data;

namespace VeLang.Core;

/// <summary>Một người có những công cụ nào. Công cụ không hỏng, không mất, nên chỉ có câu hỏi có hay chưa.</summary>
/// <param name="own">Đồ người chơi máy mang theo. Null là người chơi, dùng những thứ dân làng đã tặng.</param>
internal sealed class ToolBox(GameData data, GameState game, IReadOnlyList<string>? own)
{
    /// <param name="tool">Null là làm tay không.</param>
    public bool Has(string? tool) => tool == null || data.CongCu[tool].CoSan || (own ?? game.CongCuList).Contains(tool);
}
