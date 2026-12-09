using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DescribeVpcEndpointsResponse
{
    /// <summary>
    /// Information about each requested VPC endpoint.
    /// </summary>
    [JsonPropertyName("VpcEndpoints")]
    public required IReadOnlyList<VpcEndpoint> VpcEndpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Any errors associated with the request.
    /// </summary>
    [JsonPropertyName("VpcEndpointErrors")]
    public required IReadOnlyList<VpcEndpointError> VpcEndpointErrors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeVpcEndpointsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpoints.ValueEquals(other.VpcEndpoints)
            && VpcEndpointErrors.ValueEquals(other.VpcEndpointErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpoints);
        hash.AddValue(VpcEndpointErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
