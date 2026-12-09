using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchDomainIndex202111Request
{
    /// <summary>
    /// The name of the index to create. Must be between 1 and 255 characters and follow OpenSearch naming conventions.
    /// </summary>
    [JsonPropertyName("IndexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON schema defining index mappings, settings, and semantic enrichment configuration. The schema specifies which text fields should be automatically enriched for semantic search capabilities and includes OpenSearch index configuration parameters.
    /// </summary>
    [JsonPropertyName("IndexSchema")]
    public required IReadOnlyDictionary<string, JsonElement> IndexSchema
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchDomainIndex202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexName.ValueEquals(other.IndexName)
            && IndexSchema.ValueEquals(other.IndexSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexName);
        hash.AddValue(IndexSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
