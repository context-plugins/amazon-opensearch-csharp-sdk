using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record StorageTypeLimit
{
    /// <summary>
    /// Name of storage limits that are applicable for the given storage type. If StorageType is ebs, the following options are available: MinimumVolumeSize - Minimum volume size that is available for the given storage type. Can be empty if not applicable. MaximumVolumeSize - Maximum volume size that is available for the given storage type. Can be empty if not applicable. MaximumIops - Maximum amount of IOPS that is available for the given the storage type. Can be empty if not applicable. MinimumIops - Minimum amount of IOPS that is available for the given the storage type. Can be empty if not applica
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LimitName")]
    public string? LimitName { get; init; }

    /// <summary>
    /// The limit values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LimitValues")]
    public IReadOnlyList<string>? LimitValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StorageTypeLimit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LimitName.ValueEquals(other.LimitName)
            && LimitValues.ValueEquals(other.LimitValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LimitName);
        hash.AddValue(LimitValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
