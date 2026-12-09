using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CollectionGroupCapacityLimits
{
    /// <summary>
    /// The maximum indexing capacity for collections in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIndexingCapacityInOCU")]
    public double? MaxIndexingCapacityInOcu { get; init; }

    /// <summary>
    /// The maximum search capacity for collections in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSearchCapacityInOCU")]
    public double? MaxSearchCapacityInOcu { get; init; }

    /// <summary>
    /// The minimum indexing capacity for collections in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minIndexingCapacityInOCU")]
    public double? MinIndexingCapacityInOcu { get; init; }

    /// <summary>
    /// The minimum search capacity for collections in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minSearchCapacityInOCU")]
    public double? MinSearchCapacityInOcu { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
