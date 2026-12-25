using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mỗi trục là -1, 0 hoặc 1.</summary>
public readonly record struct MoveInput(int Dx, int Dy);

/// <summary>Việc phím E sẽ làm và ô nó tác động.</summary>
public readonly record struct Hint(string ActionId, Tile Tile);

public interface ICommand;

/// <summary>Phím E: bắt đầu việc mà <see cref="ISimulation.PeekInteract"/> đang báo. Việc <c>ngu</c> xảy ra ngay.</summary>
public sealed record Interact : ICommand;

/// <summary>Ngủ tới 06:00 hôm sau. Lúc nào cũng được, trừ khi đang làm dở việc khác.</summary>
public sealed record Sleep : ICommand;

/// <param name="Origin">Ô trên trái của nền.</param>
public sealed record PlaceBuilding(string DefId, Tile Origin) : ICommand;

/// <summary>Chỉ dời được công trình có trong <c>dung_duoc</c>.</summary>
public sealed record MoveBuilding(int BuildingId, Tile Origin) : ICommand;

public enum Result
{
    OK, KHONG_CO_GI, DANG_BAN, KHO_DAY, THIEU_THUC_AN,
    NGOAI_BAN_DO, O_KHONG_XAY_DUOC, VUONG, CHAN_DUONG, THIEU_VAT_LIEU,
}

public interface IGameEvent;

public sealed record DayStarted(int Day) : IGameEvent;

/// <summary>Người chơi vừa bước sang vùng khác.</summary>
public sealed record RegionEntered(string VillageId, string RegionId) : IGameEvent;

/// <summary>Một việc của phím E vừa làm xong và có kết quả.</summary>
public sealed record ActionDone(string ActionId, Tile Tile) : IGameEvent;

/// <summary>Đống hàng mới có, thay đổi số lượng, hoặc vừa hết và không còn trong trạng thái.</summary>
public sealed record PileChanged(int PileId) : IGameEvent;

/// <param name="Amount">Lượng tồn sau khi thay đổi.</param>
public sealed record StorageChanged(int BuildingId, string ItemId, int Amount) : IGameEvent;

/// <summary>Công trình vừa đặt, cao thêm, xong hoặc dời chỗ.</summary>
/// <param name="Stage">Tên hình đang hiện, một phần tử của <c>hinh</c>.</param>
public sealed record BuildingChanged(int BuildingId, string Stage) : IGameEvent;

/// <summary>Một hộ vừa dọn về, đang đứng ở lối vào làng.</summary>
public sealed record VillagerArrived(string VillagerId, int HouseId) : IGameEvent;

/// <summary>Dân làng vừa lấy hàng từ một đống lên vai.</summary>
public sealed record HaulPicked(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Dân làng vừa cất hàng trên vai vào kho.</summary>
public sealed record HaulDelivered(string VillagerId, string ItemId, int Amount) : IGameEvent;
