using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record BatchGetLifecyclePolicyResponse
{
    /// <summary>
    /// A list of lifecycle policies matched to the input policy name and policy type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecyclePolicyDetails")]
    public IReadOnlyList<LifecyclePolicyDetail>? LifecyclePolicyDetails { get; init; }

    /// <summary>
    /// A list of lifecycle policy names and policy types for which retrieval failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecyclePolicyErrorDetails")]
    public IReadOnlyList<LifecyclePolicyErrorDetail>? LifecyclePolicyErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetLifecyclePolicyResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LifecyclePolicyDetails.ValueEquals(other.LifecyclePolicyDetails)
            && LifecyclePolicyErrorDetails.ValueEquals(other.LifecyclePolicyErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LifecyclePolicyDetails);
        hash.AddValue(LifecyclePolicyErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
