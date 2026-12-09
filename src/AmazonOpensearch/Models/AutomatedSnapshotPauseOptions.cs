using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AutomatedSnapshotPauseOptions
{
    /// <summary>
    /// Whether automated snapshot pause is enabled for the domain.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// The timestamp at which the automated snapshot pause begins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The timestamp at which the automated snapshot pause ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The current state of the automated snapshot pause. Valid values are Active, Completed, Scheduled, and Disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAutomatedSnapshotPauseOptions? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
