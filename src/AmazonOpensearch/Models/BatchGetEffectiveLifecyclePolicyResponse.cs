using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetEffectiveLifecyclePolicyResponse
{
    /// <summary>
    /// A list of lifecycle policies applied to the OpenSearch Serverless indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveLifecyclePolicyDetails")]
    public IReadOnlyList<EffectiveLifecyclePolicyDetail>? EffectiveLifecyclePolicyDetails { get; init; }

    /// <summary>
    /// A list of resources for which retrieval failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveLifecyclePolicyErrorDetails")]
    public IReadOnlyList<EffectiveLifecyclePolicyErrorDetail>? EffectiveLifecyclePolicyErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetEffectiveLifecyclePolicyResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EffectiveLifecyclePolicyDetails.ValueEquals(other.EffectiveLifecyclePolicyDetails)
            && EffectiveLifecyclePolicyErrorDetails.ValueEquals(other.EffectiveLifecyclePolicyErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EffectiveLifecyclePolicyDetails);
        hash.AddValue(EffectiveLifecyclePolicyErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
