using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsAutoTuneMaintenanceSchedule
{
    /// <summary>
    /// Specifies timestamp at which Auto-Tune maintenance schedule start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartAt")]
    public DateTimeOffset? StartAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public EsDuration? Duration { get; init; }

    /// <summary>
    /// Specifies cron expression for a recurring maintenance schedule. See the Developer Guide for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CronExpressionForRecurrence")]
    public string? CronExpressionForRecurrence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
