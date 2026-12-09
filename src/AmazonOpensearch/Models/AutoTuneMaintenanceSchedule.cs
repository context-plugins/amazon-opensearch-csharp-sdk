using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record AutoTuneMaintenanceSchedule
{
    /// <summary>
    /// The Epoch timestamp at which the Auto-Tune maintenance schedule starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartAt")]
    public DateTimeOffset? StartAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public Duration? Duration { get; init; }

    /// <summary>
    /// A cron expression for a recurring maintenance schedule during which Auto-Tune can deploy changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CronExpressionForRecurrence")]
    public string? CronExpressionForRecurrence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
