using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DescribeElasticsearchDomainsResponse
{
    /// <summary>
    /// The status of the domains requested in the DescribeElasticsearchDomains request.
    /// </summary>
    [JsonPropertyName("DomainStatusList")]
    public required IReadOnlyList<ElasticsearchDomainStatus> DomainStatusList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeElasticsearchDomainsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainStatusList.ValueEquals(other.DomainStatusList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainStatusList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
