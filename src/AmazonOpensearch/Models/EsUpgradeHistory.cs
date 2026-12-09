using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsUpgradeHistory
{
    /// <summary>
    /// A string that describes the update briefly
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeName")]
    public string? UpgradeName { get; init; }

    /// <summary>
    /// UTC Timestamp at which the Upgrade API call was made in "yyyy-MM-ddTHH:mm:ssZ" format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    /// <summary>
    /// The overall status of the update. The status can take one of the following values: In Progress Succeeded Succeeded with Issues Failed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeStatus")]
    public UpgradeStatus? UpgradeStatus { get; init; }

    /// <summary>
    /// A list of UpgradeStepItem s representing information about each step performed as pard of a specific Upgrade or Upgrade Eligibility Check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StepsList")]
    public IReadOnlyList<EsUpgradeStepItem>? StepsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsUpgradeHistory? other)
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
