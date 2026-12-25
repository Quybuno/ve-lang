namespace VeLang.Data;

/// <param name="File">Tên tệp, ví dụ <c>data/cay/ngo.json</c>.</param>
/// <param name="Key">Đường tới khóa sai, ví dụ <c>chi_phi.go</c> hoặc <c>[1].id</c>; rỗng nếu sai cả tệp.</param>
public sealed record DataError(string File, string Key, string Message)
{
    public override string ToString() => Key == "" ? $"{File}: {Message}" : $"{File}: {Key}: {Message}";
}

/// <summary>Dữ liệu sai. Gom mọi lỗi tìm được để sửa một lượt.</summary>
public sealed class DataException(IReadOnlyList<DataError> errors) : Exception(string.Join("\n", errors))
{
    public IReadOnlyList<DataError> Errors { get; } = errors;
}
