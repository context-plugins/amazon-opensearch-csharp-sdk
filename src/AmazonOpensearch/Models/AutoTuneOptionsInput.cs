using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AutoTuneOptionsInput
{
    /// <summary>
    /// Whether Auto-Tune is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredState")]
    public DesiredStateAutoTuneOptionsInput? DesiredState { get; init; }

    /// <summary>
    /// A list of maintenance schedules during which Auto-Tune can deploy changes. Maintenance windows are deprecated and have been replaced with off-peak windows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedules")]
    public IReadOnlyList<AutoTuneMaintenanceSchedule>? MaintenanceSchedules { get; init; }

    /// <summary>
    /// Whether to schedule Auto-Tune optimizations that require blue/green deployments during the domain's configured daily off-peak window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseOffPeakWindow")]
    public bool? UseOffPeakWindow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoTuneOptionsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DesiredState.ValueEquals(other.DesiredState)
            && MaintenanceSchedules.ValueEquals(other.MaintenanceSchedules)
            && UseOffPeakWindow.ValueEquals(other.UseOffPeakWindow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DesiredState);
        hash.AddValue(MaintenanceSchedules);
        hash.AddValue(UseOffPeakWindow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
