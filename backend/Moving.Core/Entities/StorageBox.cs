namespace Moving.Core.Entities;

public sealed class StorageBox
{
    public int Number { get; init; }
    public string Label { get; init; } = string.Empty;
    public string ColorHex { get; init; } = "#B0C9EA";
}
