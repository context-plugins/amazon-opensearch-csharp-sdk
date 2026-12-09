using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CompatibleVersionsMap
{
    /// <summary>
    /// The current version that the OpenSearch Service domain is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVersion")]
    public string? SourceVersion { get; init; }

    /// <summary>
    /// The possible versions that you can upgrade the domain to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetVersions")]
    public IReadOnlyList<string>? TargetVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompatibleVersionsMap? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceVersion.ValueEquals(other.SourceVersion)
            && TargetVersions.ValueEquals(other.TargetVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceVersion);
        hash.AddValue(TargetVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
