using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mỗi trục là -1, 0 hoặc 1.</summary>
public readonly record struct MoveInput(int Dx, int Dy);

/// <summary>Việc phím E sẽ làm và ô nó tác động.</summary>
public readonly record struct Hint(string ActionId, Tile Tile);

public interface ICommand;

/// <summary>Phím E: làm việc mà <see cref="ISimulation.PeekInteract"/> đang báo.</summary>
public sealed record Interact : ICommand;

/// <summary>Ngủ tới 06:00 hôm sau, lúc nào cũng được.</summary>
public sealed record Sleep : ICommand;

/// <summary>Các mã khác ở mục 2.4 của MILESTONE_1_PLAN.md thêm dần theo đầu việc.</summary>
public enum Result { OK, KHONG_CO_GI }

public interface IGameEvent;

public sealed record DayStarted(int Day) : IGameEvent;
