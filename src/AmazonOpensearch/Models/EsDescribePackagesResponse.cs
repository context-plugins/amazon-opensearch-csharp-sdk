using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsDescribePackagesResponse
{
    /// <summary>
    /// List of PackageDetails objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageDetailsList")]
    public IReadOnlyList<EsPackageDetails>? PackageDetailsList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EsDescribePackagesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageDetailsList.ValueEquals(other.PackageDetailsList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageDetailsList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
