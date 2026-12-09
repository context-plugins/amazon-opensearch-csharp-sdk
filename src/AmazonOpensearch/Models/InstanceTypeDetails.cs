using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record InstanceTypeDetails
{
    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeInstanceTypeDetails? InstanceType { get; init; }

    /// <summary>
    /// Whether encryption at rest and node-to-node encryption are supported for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionEnabled")]
    public bool? EncryptionEnabled { get; init; }

    /// <summary>
    /// Whether Amazon Cognito access is supported for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoEnabled")]
    public bool? CognitoEnabled { get; init; }

    /// <summary>
    /// Whether logging is supported for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppLogsEnabled")]
    public bool? AppLogsEnabled { get; init; }

    /// <summary>
    /// Whether fine-grained access control is supported for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityEnabled")]
    public bool? AdvancedSecurityEnabled { get; init; }

    /// <summary>
    /// Whether UltraWarm is supported for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmEnabled")]
    public bool? WarmEnabled { get; init; }

    /// <summary>
    /// Whether the instance acts as a data node, a dedicated master node, or an UltraWarm node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRole")]
    public IReadOnlyList<string>? InstanceRole { get; init; }

    /// <summary>
    /// The supported Availability Zones for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTypeDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && EncryptionEnabled.ValueEquals(other.EncryptionEnabled)
            && CognitoEnabled.ValueEquals(other.CognitoEnabled)
            && AppLogsEnabled.ValueEquals(other.AppLogsEnabled)
            && AdvancedSecurityEnabled.ValueEquals(other.AdvancedSecurityEnabled)
            && WarmEnabled.ValueEquals(other.WarmEnabled)
            && InstanceRole.ValueEquals(other.InstanceRole)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(EncryptionEnabled);
        hash.AddValue(CognitoEnabled);
        hash.AddValue(AppLogsEnabled);
        hash.AddValue(AdvancedSecurityEnabled);
        hash.AddValue(WarmEnabled);
        hash.AddValue(InstanceRole);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
