using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchUpgradeDomain202111Request
{
    /// <summary>
    /// Name of the OpenSearch Service domain that you want to upgrade.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// OpenSearch or Elasticsearch version to which you want to upgrade, in the format Opensearch_X.Y or Elasticsearch_X.Y.
    /// </summary>
    [JsonPropertyName("TargetVersion")]
    public required string TargetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When true, indicates that an upgrade eligibility check needs to be performed. Does not actually perform the upgrade.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformCheckOnly")]
    public bool? PerformCheckOnly { get; init; }

    /// <summary>
    /// Only supports the override_main_response_version parameter and not other advanced options. You can only include this option when upgrading to an OpenSearch version. Specifies whether the domain reports its version as 7.10 so that it continues to work with Elasticsearch OSS clients and plugins.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchUpgradeDomain202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && TargetVersion.ValueEquals(other.TargetVersion)
            && PerformCheckOnly.ValueEquals(other.PerformCheckOnly)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && DeploymentStrategyOptions.ValueEquals(other.DeploymentStrategyOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(TargetVersion);
        hash.AddValue(PerformCheckOnly);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
