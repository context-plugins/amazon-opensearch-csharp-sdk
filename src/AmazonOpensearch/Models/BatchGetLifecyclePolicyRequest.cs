using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetLifecyclePolicyRequest
{
    /// <summary>
    /// The unique identifiers of policy types and policy names.
    /// </summary>
    [JsonPropertyName("identifiers")]
    public required IReadOnlyList<LifecyclePolicyIdentifier> Identifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetLifecyclePolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifiers.ValueEquals(other.Identifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
