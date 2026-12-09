using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record ClonedBlueGreenUpgradeDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficSplit")]
    public TrafficPercents? TrafficSplit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduledAction")]
    public ClonedBlueGreenScheduledAction? ScheduledAction { get; init; }

    /// <summary>
    /// The retention period, in hours, for the cluster that you cut over from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetentionInHours")]
    public int? RetentionInHours { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
