using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record GetCompatibleVersionsResponse
{
    /// <summary>
    /// A map of OpenSearch or Elasticsearch versions and the versions you can upgrade them to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompatibleVersions")]
    public IReadOnlyList<CompatibleVersionsMap>? CompatibleVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCompatibleVersionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompatibleVersions.ValueEquals(other.CompatibleVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompatibleVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
