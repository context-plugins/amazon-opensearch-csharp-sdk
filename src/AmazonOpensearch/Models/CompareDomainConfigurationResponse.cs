using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CompareDomainConfigurationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain that was compared from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDomainArn")]
    public string? SourceDomainArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain that was compared against.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDomainArn")]
    public string? TargetDomainArn { get; init; }

    /// <summary>
    /// The comparison result for each category you requested, keyed by category name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Categories")]
    public IReadOnlyDictionary<string, CategoryDiffResult>? Categories
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompareDomainConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceDomainArn.ValueEquals(other.SourceDomainArn)
            && TargetDomainArn.ValueEquals(other.TargetDomainArn)
            && Categories.ValueEquals(other.Categories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceDomainArn);
        hash.AddValue(TargetDomainArn);
        hash.AddValue(Categories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
