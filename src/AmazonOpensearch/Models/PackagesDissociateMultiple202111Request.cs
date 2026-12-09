using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackagesDissociateMultiple202111Request
{
    /// <summary>
    /// A list of package IDs to be dissociated from a domain.
    /// </summary>
    [JsonPropertyName("PackageList")]
    public required IReadOnlyList<string> PackageList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PackagesDissociateMultiple202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageList.ValueEquals(other.PackageList)
            && DomainName.ValueEquals(other.DomainName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageList);
        hash.AddValue(DomainName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
