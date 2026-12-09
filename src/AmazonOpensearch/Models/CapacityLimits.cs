using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CapacityLimits
{
    /// <summary>
    /// The maximum indexing capacity for collections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIndexingCapacityInOCU")]
    public int? MaxIndexingCapacityInOcu { get; init; }

    /// <summary>
    /// The maximum search capacity for collections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSearchCapacityInOCU")]
    public int? MaxSearchCapacityInOcu { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
