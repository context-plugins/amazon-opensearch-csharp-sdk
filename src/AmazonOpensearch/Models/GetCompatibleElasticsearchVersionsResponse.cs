using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record GetCompatibleElasticsearchVersionsResponse
{
    /// <summary>
    /// A map of compatible Elasticsearch versions returned as part of the GetCompatibleElasticsearchVersions operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompatibleElasticsearchVersions")]
    public IReadOnlyList<EsCompatibleVersionsMap>? CompatibleElasticsearchVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCompatibleElasticsearchVersionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompatibleElasticsearchVersions.ValueEquals(other.CompatibleElasticsearchVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompatibleElasticsearchVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
