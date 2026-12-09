using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record UpgradeStepItem
{
    /// <summary>
    /// One of three steps that an upgrade or upgrade eligibility check goes through: PreUpgradeCheck Snapshot Upgrade
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStep")]
    public UpgradeStepUpgradeStepItem? UpgradeStep { get; init; }

    /// <summary>
    /// The current status of the upgrade. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStepStatus")]
    public UpgradeStepStatusUpgradeStepItem? UpgradeStepStatus { get; init; }

    /// <summary>
    /// A list of strings containing detailed information about the errors encountered in a particular step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Issues")]
    public IReadOnlyList<string>? Issues { get; init; }

    /// <summary>
    /// The floating point value representing the progress percentage of a particular step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressPercent")]
    public double? ProgressPercent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpgradeStepItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpgradeStep.ValueEquals(other.UpgradeStep)
            && UpgradeStepStatus.ValueEquals(other.UpgradeStepStatus)
            && Issues.ValueEquals(other.Issues)
            && ProgressPercent.ValueEquals(other.ProgressPercent)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpgradeStep);
        hash.AddValue(UpgradeStepStatus);
        hash.AddValue(Issues);
        hash.AddValue(ProgressPercent);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
