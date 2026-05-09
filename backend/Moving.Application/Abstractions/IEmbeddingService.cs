namespace Moving.Application.Abstractions;

public interface IEmbeddingService
{
    Task<double[]> GenerateEmbeddingAsync(string text, int dimensions, CancellationToken cancellationToken);
}
