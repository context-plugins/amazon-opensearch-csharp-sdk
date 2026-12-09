using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsUpgradeStepItem
{
    /// <summary>
    /// Represents one of 3 steps that an Upgrade or Upgrade Eligibility Check does through: PreUpgradeCheck Snapshot Upgrade
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStep")]
    public UpgradeStep? UpgradeStep { get; init; }

    /// <summary>
    /// The status of a particular step during an upgrade. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStepStatus")]
    public UpgradeStepStatus? UpgradeStepStatus { get; init; }

    /// <summary>
    /// A list of strings containing detailed information about the errors encountered in a particular step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Issues")]
    public IReadOnlyList<string>? Issues { get; init; }

    /// <summary>
    /// The Floating point value representing progress percentage of a particular step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressPercent")]
    public double? ProgressPercent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsUpgradeStepItem? other)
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
