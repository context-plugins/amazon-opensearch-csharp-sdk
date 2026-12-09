using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CancelDomainConfigChangeResponse
{
    /// <summary>
    /// The unique identifiers of the changes that were cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelledChangeIds")]
    public IReadOnlyList<string>? CancelledChangeIds { get; init; }

    /// <summary>
    /// The domain change properties that were cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelledChangeProperties")]
    public IReadOnlyList<CancelledChangeProperty>? CancelledChangeProperties { get; init; }

    /// <summary>
    /// Whether or not the request was a dry run. If True, the changes were not actually cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelDomainConfigChangeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CancelledChangeIds.ValueEquals(other.CancelledChangeIds)
            && CancelledChangeProperties.ValueEquals(other.CancelledChangeProperties)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CancelledChangeIds);
        hash.AddValue(CancelledChangeProperties);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
