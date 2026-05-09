using System.Net.Http.Json;

namespace Moving.Frontend.Services;

public sealed class InventoryApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<StorageBoxDto>> GetBoxesAsync(CancellationToken cancellationToken = default)
    {
        var data = await httpClient.GetFromJsonAsync<List<StorageBoxDto>>("api/boxes", cancellationToken);
        return data ?? [];
    }

    public async Task<IReadOnlyList<StoredItemDto>> GetItemsAsync(CancellationToken cancellationToken = default)
    {
        var data = await httpClient.GetFromJsonAsync<List<StoredItemDto>>("api/items", cancellationToken);
        return data ?? [];
    }

    public async Task<StoredItemDto?> AddItemAsync(AddItemRequest request, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/items", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<StoredItemDto>(cancellationToken: cancellationToken);
    }

    public async Task<AskLocationResponse> AskLocationAsync(string question, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/query", new AskLocationRequest(question), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return new AskLocationResponse(false, "Nao foi possivel consultar o backend.", null, null, null);
        }

        return await response.Content.ReadFromJsonAsync<AskLocationResponse>(cancellationToken: cancellationToken)
            ?? new AskLocationResponse(false, "Resposta vazia do backend.", null, null, null);
    }
}

public sealed record StorageBoxDto(int Number, string Label, string ColorHex);
public sealed record StoredItemDto(Guid Id, string Name, string Description, int BoxNumber, DateTimeOffset CreatedAt);
public sealed record AddItemRequest(string Name, string Description, int BoxNumber);
public sealed record AskLocationRequest(string Question);
public sealed record AskLocationResponse(bool Found, string Message, string? ItemName, int? BoxNumber, double? Score);
