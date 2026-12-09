using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record ListDirectQueryDataSourcesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A list of the direct query data sources that are returned by the ListDirectQueryDataSources API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectQueryDataSources")]
    public IReadOnlyList<DirectQueryDataSource>? DirectQueryDataSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDirectQueryDataSourcesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && DirectQueryDataSources.ValueEquals(other.DirectQueryDataSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(DirectQueryDataSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
