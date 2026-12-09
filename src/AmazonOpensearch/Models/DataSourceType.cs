using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DataSourceType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3GlueDataCatalog")]
    public S3GlueDataCatalog? S3GlueDataCatalog { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
