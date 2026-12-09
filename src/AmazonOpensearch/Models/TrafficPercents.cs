using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record TrafficPercents
{
    /// <summary>
    /// The percentage of search traffic sent to the primary cluster.
    /// </summary>
    [JsonPropertyName("PrimaryReadTrafficPercent")]
    public required int PrimaryReadTrafficPercent { get; init; }

    /// <summary>
    /// The percentage of search traffic sent to the cloned cluster.
    /// </summary>
    [JsonPropertyName("CloneReadTrafficPercent")]
    public required int CloneReadTrafficPercent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
