namespace Moving.Ai.LmStudio;

public sealed class LmStudioOptions
{
    public string BaseUrl { get; init; } = "http://localhost:1234/v1";
    public string Model { get; init; } = "text-embedding-nomic-embed-text-v1.5";
    public string ApiKey { get; init; } = "lm-studio";
}
