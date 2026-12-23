using System.Text.Json.Serialization;

namespace Assignment2;

public sealed record Metadata
{
    [JsonPropertyName("zipCode")]
    public required int ZipCode { get; init; }

    [JsonPropertyName("notes")]
    public required string Notes { get; init; }
}
