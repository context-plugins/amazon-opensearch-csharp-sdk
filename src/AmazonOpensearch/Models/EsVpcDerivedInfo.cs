using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsVpcDerivedInfo
{
    /// <summary>
    /// The VPC Id for the Elasticsearch domain. Exists only if the domain was created with VPCOptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// Specifies the subnets for VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The availability zones for the Elasticsearch domain. Exists only if the domain was created with VPCOptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Specifies the security groups for VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsVpcDerivedInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
