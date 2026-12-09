using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record TrafficSplitRequestOptions
{
    /// <summary>
    /// The traffic shifting strategy. The only valid value is ShiftReadTrafficPercent.
    /// </summary>
    [JsonPropertyName("Strategy")]
    public string Strategy { get; } = "ShiftReadTrafficPercent";

    /// <summary>
    /// The percentage of search traffic, from 0 to 100, to send to the cloned cluster. The rest goes to the primary cluster.
    /// </summary>
    [JsonPropertyName("CloneReadTrafficPercent")]
    public required int CloneReadTrafficPercent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
