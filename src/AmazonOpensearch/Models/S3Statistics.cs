using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record S3Statistics
{
    /// <summary>
    /// The number of Amazon S3 objects discovered for ingestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectsDiscovered")]
    public int? ObjectsDiscovered { get; init; }

    /// <summary>
    /// The number of Amazon S3 objects successfully ingested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectsIngested")]
    public int? ObjectsIngested { get; init; }

    /// <summary>
    /// The number of Amazon S3 objects that failed to be ingested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectsFailed")]
    public int? ObjectsFailed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
