using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record StorageType
{
    /// <summary>
    /// The name of the storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageTypeName")]
    public string? StorageTypeName { get; init; }

    /// <summary>
    /// The storage sub-type, such as gp3 or io1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageSubTypeName")]
    public string? StorageSubTypeName { get; init; }

    /// <summary>
    /// Limits that are applicable for the given storage type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageTypeLimits")]
    public IReadOnlyList<StorageTypeLimit>? StorageTypeLimits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StorageType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageTypeName.ValueEquals(other.StorageTypeName)
            && StorageSubTypeName.ValueEquals(other.StorageSubTypeName)
            && StorageTypeLimits.ValueEquals(other.StorageTypeLimits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageTypeName);
        hash.AddValue(StorageSubTypeName);
        hash.AddValue(StorageTypeLimits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
