using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DiffItems
{
    /// <summary>
    /// The names of items that exist only on the source domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceOnly")]
    public IReadOnlyList<string>? SourceOnly { get; init; }

    /// <summary>
    /// The names of items that exist only on the target domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetOnly")]
    public IReadOnlyList<string>? TargetOnly { get; init; }

    /// <summary>
    /// The items that exist on both domains but differ, with the diverging fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Diverged")]
    public IReadOnlyList<DivergentItem>? Diverged { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiffItems? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceOnly.ValueEquals(other.SourceOnly)
            && TargetOnly.ValueEquals(other.TargetOnly)
            && Diverged.ValueEquals(other.Diverged)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceOnly);
        hash.AddValue(TargetOnly);
        hash.AddValue(Diverged);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
