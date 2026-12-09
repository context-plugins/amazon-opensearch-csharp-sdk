using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ListElasticsearchInstanceTypesResponse
{
    /// <summary>
    /// List of instance types supported by Amazon Elasticsearch service for given ElasticsearchVersion
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchInstanceTypes")]
    public IReadOnlyList<ElasticsearchInstanceTypeListElasticsearchInstanceTypesResponse>? ElasticsearchInstanceTypes { get; init; }

    /// <summary>
    /// In case if there are more results available NextToken would be present, make further request to the same API with received NextToken to paginate remaining results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListElasticsearchInstanceTypesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ElasticsearchInstanceTypes.ValueEquals(other.ElasticsearchInstanceTypes)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ElasticsearchInstanceTypes);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
