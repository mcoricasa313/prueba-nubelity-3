namespace pruebatecnica.nubelity.Models.Dtos;

public sealed class BulkBookImportResult
{
    public int CreatedCount { get; init; }
    public int ErrorCount { get; init; }
    public IReadOnlyList<BulkBookImportRowError> Errors { get; init; } = Array.Empty<BulkBookImportRowError>();
}

public sealed class BulkBookImportRowError
{
    public int RowNumber { get; init; }
    public string Message { get; init; } = string.Empty;
}
