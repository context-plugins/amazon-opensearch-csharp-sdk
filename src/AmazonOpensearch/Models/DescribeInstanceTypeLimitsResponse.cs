using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DescribeInstanceTypeLimitsResponse
{
    /// <summary>
    /// Map that contains all applicable instance type limits.data refers to data nodes.master refers to dedicated master nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LimitsByRole")]
    public IReadOnlyDictionary<string, Limits>? LimitsByRole
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeInstanceTypeLimitsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LimitsByRole.ValueEquals(other.LimitsByRole)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LimitsByRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
