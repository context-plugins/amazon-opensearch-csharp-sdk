using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsAutoTuneOptionsInput
{
    /// <summary>
    /// Specifies the Auto-Tune desired state. Valid values are ENABLED, DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredState")]
    public DesiredStateVariantUpvjhq? DesiredState { get; init; }

    /// <summary>
    /// Specifies list of maitenance schedules. See the Developer Guide for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceSchedules")]
    public IReadOnlyList<EsAutoTuneMaintenanceSchedule>? MaintenanceSchedules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsAutoTuneOptionsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DesiredState.ValueEquals(other.DesiredState)
            && MaintenanceSchedules.ValueEquals(other.MaintenanceSchedules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DesiredState);
        hash.AddValue(MaintenanceSchedules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
