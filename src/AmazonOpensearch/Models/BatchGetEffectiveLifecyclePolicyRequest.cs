using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetEffectiveLifecyclePolicyRequest
{
    /// <summary>
    /// The unique identifiers of policy types and resource names.
    /// </summary>
    [JsonPropertyName("resourceIdentifiers")]
    public required IReadOnlyList<LifecyclePolicyResourceIdentifier> ResourceIdentifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetEffectiveLifecyclePolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIdentifiers.ValueEquals(other.ResourceIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
