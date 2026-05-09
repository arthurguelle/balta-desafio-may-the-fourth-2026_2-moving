namespace Moving.Application.Contracts;

public sealed class AskLocationResponse
{
    public bool Found { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ItemName { get; init; }
    public int? BoxNumber { get; init; }
    public double? Score { get; init; }
}
