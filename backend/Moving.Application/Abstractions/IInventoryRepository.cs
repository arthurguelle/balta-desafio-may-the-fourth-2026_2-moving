using Moving.Core.Entities;
using Moving.Core.Models;

namespace Moving.Application.Abstractions;

public interface IInventoryRepository
{
    Task EnsureSchemaAsync(CancellationToken cancellationToken);
    Task<bool> BoxExistsAsync(int boxNumber, CancellationToken cancellationToken);
    Task<IReadOnlyList<StorageBox>> GetBoxesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<StoredItem>> GetItemsAsync(CancellationToken cancellationToken);
    Task<StoredItem?> GetLatestItemByBoxAsync(int boxNumber, CancellationToken cancellationToken);
    Task<StoredItem> AddItemAsync(StoredItem item, double[] embedding, CancellationToken cancellationToken);
    Task<StoredItem> UpdateItemAsync(StoredItem item, double[] embedding, CancellationToken cancellationToken);
    Task<IReadOnlyList<RetrievedItem>> RetrieveByEmbeddingAsync(double[] embedding, int topK, CancellationToken cancellationToken);
}
