using Moving.Core.Entities;

namespace Moving.Core.Models;

public sealed class RetrievedItem
{
    public StoredItem Item { get; init; } = new();
    public double Score { get; init; }
}
