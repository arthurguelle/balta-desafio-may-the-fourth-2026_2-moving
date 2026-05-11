using Microsoft.Extensions.Options;
using Moving.Application.Abstractions;
using Moving.Application.Contracts;
using Moving.Core.Entities;

namespace Moving.Application.Services;

public sealed class InventoryService(
    IInventoryRepository inventoryRepository,
    IEmbeddingService embeddingService,
    IOptions<RagOptions> ragOptions) : IInventoryService
{
    private readonly RagOptions _ragOptions = ragOptions.Value;

    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        return inventoryRepository.EnsureSchemaAsync(cancellationToken);
    }

    public async Task<StoredItem> AddItemAsync(AddItemRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("O nome do item é obrigatório.");
        }

        if (request.BoxNumber <= 0)
        {
            throw new ArgumentException("A caixa deve ser maior que zero.");
        }

        var boxExists = await inventoryRepository.BoxExistsAsync(request.BoxNumber, cancellationToken);
        if (!boxExists)
        {
            throw new ArgumentException($"A caixa {request.BoxNumber} nao existe.");
        }

        var existingItem = await inventoryRepository.GetLatestItemByBoxAsync(request.BoxNumber, cancellationToken);
        if (existingItem is not null && !request.ReplaceExistingInBox)
        {
            throw new ArgumentException($"A caixa {request.BoxNumber} ja possui o item '{existingItem.Name}'. Confirme a substituicao para modificar o item da caixa.");
        }

        var item = new StoredItem
        {
            Id = existingItem?.Id ?? Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            BoxNumber = request.BoxNumber,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var embeddingText = $"item: {item.Name}; descricao: {item.Description}; caixa: {item.BoxNumber}";
        var embedding = await embeddingService.GenerateEmbeddingAsync(embeddingText, _ragOptions.EmbeddingDimensions, cancellationToken);

        if (existingItem is not null)
        {
            return await inventoryRepository.UpdateItemAsync(item, embedding, cancellationToken);
        }

        return await inventoryRepository.AddItemAsync(item, embedding, cancellationToken);
    }

    public Task<IReadOnlyList<StorageBox>> GetBoxesAsync(CancellationToken cancellationToken)
    {
        return inventoryRepository.GetBoxesAsync(cancellationToken);
    }

    public Task<IReadOnlyList<StoredItem>> GetItemsAsync(CancellationToken cancellationToken)
    {
        return inventoryRepository.GetItemsAsync(cancellationToken);
    }

    public async Task<AskLocationResponse> AskLocationAsync(AskLocationRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return new AskLocationResponse
            {
                Found = false,
                Message = "Digite uma pergunta para localizar o item."
            };
        }

        var embedding = await embeddingService.GenerateEmbeddingAsync(request.Question.Trim(), _ragOptions.EmbeddingDimensions, cancellationToken);
        var candidates = await inventoryRepository.RetrieveByEmbeddingAsync(embedding, _ragOptions.TopK, cancellationToken);
        var best = candidates.OrderByDescending(c => c.Score).FirstOrDefault();

        if (best is null || best.Score < _ragOptions.MinScore)
        {
            return new AskLocationResponse
            {
                Found = false,
                Message = "Nao encontrei com confianca suficiente. Tente descrever melhor o item."
            };
        }

        return new AskLocationResponse
        {
            Found = true,
            ItemName = best.Item.Name,
            BoxNumber = best.Item.BoxNumber,
            Score = best.Score,
            Message = $"O item '{best.Item.Name}' esta na caixa {best.Item.BoxNumber}."
        };
    }
}
