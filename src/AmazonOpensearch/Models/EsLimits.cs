using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsLimits
{
    /// <summary>
    /// StorageType represents the list of storage related types and attributes that are available for given InstanceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageTypes")]
    public IReadOnlyList<EsStorageType>? StorageTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceLimits")]
    public InstanceLimits? InstanceLimits { get; init; }

    /// <summary>
    /// List of additional limits that are specific to a given InstanceType and for each of it's InstanceRole .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalLimits")]
    public IReadOnlyList<EsAdditionalLimit>? AdditionalLimits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsLimits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageTypes.ValueEquals(other.StorageTypes)
            && InstanceLimits.ValueEquals(other.InstanceLimits)
            && AdditionalLimits.ValueEquals(other.AdditionalLimits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageTypes);
        hash.AddValue(InstanceLimits);
        hash.AddValue(AdditionalLimits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
