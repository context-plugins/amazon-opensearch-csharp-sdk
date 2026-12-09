using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CapacityDetails
{
    /// <summary>
    /// The current capacity in OpenSearch Compute Units (OCUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityInOcu")]
    public double? CapacityInOcu { get; init; }

    /// <summary>
    /// The current autoscaling status for the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoscalingStatus")]
    public string? AutoscalingStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
