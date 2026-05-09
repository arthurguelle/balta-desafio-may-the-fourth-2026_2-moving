namespace Moving.Core.Entities;

public sealed class StoredItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int BoxNumber { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
