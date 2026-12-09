using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchDomainIndex202111RequestUpdateIndex
{
    /// <summary>
    /// The updated JSON schema for the index including any changes to mappings, settings, and semantic enrichment configuration.
    /// </summary>
    [JsonPropertyName("IndexSchema")]
    public required IReadOnlyDictionary<string, JsonElement> IndexSchema
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchDomainIndex202111RequestUpdateIndex? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexSchema.ValueEquals(other.IndexSchema)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexSchema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
