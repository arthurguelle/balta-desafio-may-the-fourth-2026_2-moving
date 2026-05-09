using Moving.Application.Contracts;
using Moving.Core.Entities;

namespace Moving.Application.Abstractions;

public interface IInventoryService
{
    Task InitializeAsync(CancellationToken cancellationToken);
    Task<StoredItem> AddItemAsync(AddItemRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<StorageBox>> GetBoxesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<StoredItem>> GetItemsAsync(CancellationToken cancellationToken);
    Task<AskLocationResponse> AskLocationAsync(AskLocationRequest request, CancellationToken cancellationToken);
}
