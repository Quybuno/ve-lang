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

/// <summary>Các mã khác ở mục 2.4 của MILESTONE_1_PLAN.md thêm dần theo đầu việc.</summary>
public enum Result { OK, KHONG_CO_GI, DANG_BAN, KHO_DAY, THIEU_THUC_AN }

public interface IGameEvent;

public sealed record DayStarted(int Day) : IGameEvent;

/// <summary>Một việc của phím E vừa làm xong và có kết quả.</summary>
public sealed record ActionDone(string ActionId, Tile Tile) : IGameEvent;

/// <summary>Đống hàng mới có, thay đổi số lượng, hoặc vừa hết và không còn trong trạng thái.</summary>
public sealed record PileChanged(int PileId) : IGameEvent;

/// <param name="Amount">Lượng tồn sau khi thay đổi.</param>
public sealed record StorageChanged(int BuildingId, string ItemId, int Amount) : IGameEvent;
