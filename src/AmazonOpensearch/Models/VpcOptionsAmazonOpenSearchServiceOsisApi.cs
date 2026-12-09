using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record VpcOptionsAmazonOpenSearchServiceOsisApi
{
    /// <summary>
    /// A list of subnet IDs associated with the VPC endpoint.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of security groups associated with the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcAttachmentOptions")]
    public VpcAttachmentOptions? VpcAttachmentOptions { get; init; }

    /// <summary>
    /// Defines whether you or Amazon OpenSearch Ingestion service create and manage the VPC endpoint configured for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointManagement")]
    public VpcEndpointManagement? VpcEndpointManagement { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcOptionsAmazonOpenSearchServiceOsisApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && VpcAttachmentOptions.ValueEquals(other.VpcAttachmentOptions)
            && VpcEndpointManagement.ValueEquals(other.VpcEndpointManagement)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(VpcAttachmentOptions);
        hash.AddValue(VpcEndpointManagement);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
