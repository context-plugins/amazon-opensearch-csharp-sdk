using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsListVpcEndpointsResponse
{
    /// <summary>
    /// Information about each endpoint.
    /// </summary>
    [JsonPropertyName("VpcEndpointSummaryList")]
    public required IReadOnlyList<VpcEndpointSummary> VpcEndpointSummaryList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    [JsonPropertyName("NextToken")]
    public required string NextToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsListVpcEndpointsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointSummaryList.ValueEquals(other.VpcEndpointSummaryList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointSummaryList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
