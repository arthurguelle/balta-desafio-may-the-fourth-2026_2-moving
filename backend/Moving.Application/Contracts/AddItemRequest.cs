namespace Moving.Application.Contracts;

public sealed class AddItemRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int BoxNumber { get; init; }
    public bool ReplaceExistingInBox { get; init; }
}
