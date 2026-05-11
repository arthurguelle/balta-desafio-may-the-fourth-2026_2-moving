using System.Net.Http.Json;

namespace Moving.Frontend.Services;

public sealed class InventoryApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<StorageBoxDto>> GetBoxesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var data = await httpClient.GetFromJsonAsync<List<StorageBoxDto>>("api/boxes", cancellationToken);
            return data ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<IReadOnlyList<StoredItemDto>> GetItemsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var data = await httpClient.GetFromJsonAsync<List<StoredItemDto>>("api/items", cancellationToken);
            return data ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<ApiResult<StoredItemDto>> AddItemAsync(AddItemRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("api/items", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(cancellationToken: cancellationToken);
                return new ApiResult<StoredItemDto>(false, null, error?.Error ?? "Nao foi possivel salvar o item.");
            }

            var data = await response.Content.ReadFromJsonAsync<StoredItemDto>(cancellationToken: cancellationToken);
            return data is null
                ? new ApiResult<StoredItemDto>(false, null, "Resposta vazia do backend.")
                : new ApiResult<StoredItemDto>(true, data, null);
        }
        catch
        {
            return new ApiResult<StoredItemDto>(false, null, "Backend indisponivel no momento.");
        }
    }

    public async Task<AskLocationResponse> AskLocationAsync(string question, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("api/query", new AskLocationRequest(question), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new AskLocationResponse(false, "Nao foi possivel consultar o backend.", null, null, null);
            }

            return await response.Content.ReadFromJsonAsync<AskLocationResponse>(cancellationToken: cancellationToken)
                ?? new AskLocationResponse(false, "Resposta vazia do backend.", null, null, null);
        }
        catch
        {
            return new AskLocationResponse(false, "Backend indisponivel no momento.", null, null, null);
        }
    }
}

public sealed record StorageBoxDto(int Number, string Label, string ColorHex);
public sealed record StoredItemDto(Guid Id, string Name, string Description, int BoxNumber, DateTimeOffset CreatedAt);
public sealed record AddItemRequest(string Name, string Description, int BoxNumber, bool ReplaceExistingInBox = false);
public sealed record AskLocationRequest(string Question);
public sealed record AskLocationResponse(bool Found, string Message, string? ItemName, int? BoxNumber, double? Score);
public sealed record ApiErrorResponse(string Error);
public sealed record ApiResult<T>(bool Success, T? Data, string? Error);
