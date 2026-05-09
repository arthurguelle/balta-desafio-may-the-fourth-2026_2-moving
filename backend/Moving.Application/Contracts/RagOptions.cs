namespace Moving.Application.Contracts;

public sealed class RagOptions
{
    public int EmbeddingDimensions { get; init; } = 384;
    public int TopK { get; init; } = 5;
    public double MinScore { get; init; } = 0.20;
}
