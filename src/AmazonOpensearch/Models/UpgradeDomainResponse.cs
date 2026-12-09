using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record UpgradeDomainResponse
{
    /// <summary>
    /// The unique identifier of the domain upgrade.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpgradeId")]
    public string? UpgradeId { get; init; }

    /// <summary>
    /// The name of the domain that was upgraded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// OpenSearch or Elasticsearch version that the domain was upgraded to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetVersion")]
    public string? TargetVersion { get; init; }

    /// <summary>
    /// When true, indicates that an upgrade eligibility check was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformCheckOnly")]
    public bool? PerformCheckOnly { get; init; }

    /// <summary>
    /// The advanced options configuration for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStrategyOptions")]
    public DeploymentStrategyOverrideOptions? DeploymentStrategyOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeProgressDetails")]
    public ChangeProgressDetails? ChangeProgressDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpgradeDomainResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpgradeId.ValueEquals(other.UpgradeId)
            && DomainName.ValueEquals(other.DomainName)
            && TargetVersion.ValueEquals(other.TargetVersion)
            && PerformCheckOnly.ValueEquals(other.PerformCheckOnly)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && DeploymentStrategyOptions.ValueEquals(other.DeploymentStrategyOptions)
            && ChangeProgressDetails.ValueEquals(other.ChangeProgressDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpgradeId);
        hash.AddValue(DomainName);
        hash.AddValue(TargetVersion);
        hash.AddValue(PerformCheckOnly);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(ChangeProgressDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
