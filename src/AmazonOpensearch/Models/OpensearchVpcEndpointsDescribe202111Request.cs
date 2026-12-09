using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchVpcEndpointsDescribe202111Request
{
    /// <summary>
    /// The unique identifiers of the endpoints to get information about.
    /// </summary>
    [JsonPropertyName("VpcEndpointIds")]
    public required IReadOnlyList<string> VpcEndpointIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchVpcEndpointsDescribe202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointIds.ValueEquals(other.VpcEndpointIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
