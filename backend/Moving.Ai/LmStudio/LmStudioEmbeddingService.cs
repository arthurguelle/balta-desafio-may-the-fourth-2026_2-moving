using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Moving.Application.Abstractions;

namespace Moving.Ai.LmStudio;

public sealed class LmStudioEmbeddingService(
    HttpClient httpClient,
    IOptions<LmStudioOptions> options) : IEmbeddingService
{
    private readonly LmStudioOptions _options = options.Value;

    public async Task<double[]> GenerateEmbeddingAsync(string text, int dimensions, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl.TrimEnd('/')}/embeddings")
            {
                Content = new StringContent(JsonSerializer.Serialize(new
                {
                    model = _options.Model,
                    input = text
                }), Encoding.UTF8, "application/json")
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

            using var response = await httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var embedding = document
                .RootElement
                .GetProperty("data")[0]
                .GetProperty("embedding")
                .EnumerateArray()
                .Select(x => x.GetDouble())
                .ToArray();

            if (embedding.Length == 0)
            {
                return BuildFallbackEmbedding(text, dimensions);
            }

            if (embedding.Length == dimensions)
            {
                return embedding;
            }

            return ResizeEmbedding(embedding, dimensions);
        }
        catch
        {
            return BuildFallbackEmbedding(text, dimensions);
        }
    }

    private static double[] ResizeEmbedding(double[] source, int dimensions)
    {
        var result = new double[dimensions];
        if (source.Length == 0)
        {
            return result;
        }

        for (var i = 0; i < dimensions; i++)
        {
            result[i] = source[i % source.Length];
        }

        return result;
    }

    private static double[] BuildFallbackEmbedding(string text, int dimensions)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        var result = new double[dimensions];

        for (var i = 0; i < dimensions; i++)
        {
            result[i] = (bytes[i % bytes.Length] / 255.0) - 0.5;
        }

        return result;
    }
}
