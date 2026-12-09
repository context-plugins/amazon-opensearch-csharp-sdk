using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetVpcEndpointResponse
{
    /// <summary>
    /// Details about the specified VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointDetails")]
    public IReadOnlyList<VpcEndpointDetail>? VpcEndpointDetails { get; init; }

    /// <summary>
    /// Error information for a failed request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcEndpointErrorDetails")]
    public IReadOnlyList<VpcEndpointErrorDetail>? VpcEndpointErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetVpcEndpointResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointDetails.ValueEquals(other.VpcEndpointDetails)
            && VpcEndpointErrorDetails.ValueEquals(other.VpcEndpointErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointDetails);
        hash.AddValue(VpcEndpointErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
