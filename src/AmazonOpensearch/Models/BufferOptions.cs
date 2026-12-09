using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BufferOptions
{
    /// <summary>
    /// Whether persistent buffering should be enabled.
    /// </summary>
    [JsonPropertyName("PersistentBufferEnabled")]
    public required bool PersistentBufferEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
