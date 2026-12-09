using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetCollectionGroupResponse
{
    /// <summary>
    /// Details about each collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionGroupDetails")]
    public IReadOnlyList<CollectionGroupDetail>? CollectionGroupDetails { get; init; }

    /// <summary>
    /// Error information for the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionGroupErrorDetails")]
    public IReadOnlyList<CollectionGroupErrorDetail>? CollectionGroupErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetCollectionGroupResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CollectionGroupDetails.ValueEquals(other.CollectionGroupDetails)
            && CollectionGroupErrorDetails.ValueEquals(other.CollectionGroupErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CollectionGroupDetails);
        hash.AddValue(CollectionGroupErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
