using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AutoTuneOptions
{
    /// <summary>
    /// Whether Auto-Tune is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredState")]
    public DesiredStateAutoTuneOptions? DesiredState { get; init; }

    /// <summary>
    /// When disabling Auto-Tune, specify NO_ROLLBACK to retain all prior Auto-Tune settings or DEFAULT_ROLLBACK to revert to the OpenSearch Service defaults. If you specify DEFAULT_ROLLBACK, you must include a MaintenanceSchedule in the request. Otherwise, OpenSearch Service is unable to perform the rollback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackOnDisable")]
    public RollbackOnDisable? RollbackOnDisable { get; init; }

    /// <summary>
    /// DEPRECATED. Use off-peak window instead. A list of maintenance schedules during which Auto-Tune can deploy changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedules")]
    public IReadOnlyList<AutoTuneMaintenanceSchedule>? MaintenanceSchedules { get; init; }

    /// <summary>
    /// Whether to use the domain's off-peak window to deploy configuration changes on the domain rather than a maintenance schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseOffPeakWindow")]
    public bool? UseOffPeakWindow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoTuneOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DesiredState.ValueEquals(other.DesiredState)
            && RollbackOnDisable.ValueEquals(other.RollbackOnDisable)
            && MaintenanceSchedules.ValueEquals(other.MaintenanceSchedules)
            && UseOffPeakWindow.ValueEquals(other.UseOffPeakWindow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DesiredState);
        hash.AddValue(RollbackOnDisable);
        hash.AddValue(MaintenanceSchedules);
        hash.AddValue(UseOffPeakWindow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
