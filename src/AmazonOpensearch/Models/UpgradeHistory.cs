using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record UpgradeHistory
{
    /// <summary>
    /// A string that describes the upgrade.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeName")]
    public string? UpgradeName { get; init; }

    /// <summary>
    /// UTC timestamp at which the upgrade API call was made, in the format yyyy-MM-ddTHH:mm:ssZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    /// <summary>
    /// The current status of the upgrade. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStatus")]
    public UpgradeStatusUpgradeHistory? UpgradeStatus { get; init; }

    /// <summary>
    /// A list of each step performed as part of a specific upgrade or upgrade eligibility check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepsList")]
    public IReadOnlyList<UpgradeStepItem>? StepsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpgradeHistory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpgradeName.ValueEquals(other.UpgradeName)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && UpgradeStatus.ValueEquals(other.UpgradeStatus)
            && StepsList.ValueEquals(other.StepsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpgradeName);
        hash.AddValue(StartTimestamp);
        hash.AddValue(UpgradeStatus);
        hash.AddValue(StepsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
