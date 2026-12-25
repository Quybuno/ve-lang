using VeLang.Data;

namespace VeLang.Core;

/// <summary>Sân phơi: món còn ướt trải lên sân, qua một ngày nắng thì khô. Ngày mưa thì nằm chờ, không hỏng.</summary>
internal sealed class DryingSystem(TrangThaiNguoiChoi player, TrangThaiVung state, VillageMap map, StorageSystem storage, CalendarSystem calendar)
{
    /// <summary>Ô này thuộc một sân phơi đã xong, và tay đang cầm món phơi được.</summary>
    public bool CanSpread(Tile t) => player.Tay is { } hand && map.DriesInto(t, hand.Mon) != null;

    /// <summary>Gọi trước khi sang ngày.</summary>
    public void Night()
    {
        if (calendar.IsRaining) return;
        foreach (TrangThaiDong pile in state.DongList.ToArray())
            if (map.DriesInto(pile.O, pile.Mon) is { } dry) storage.Turn(pile, dry);
    }
}
