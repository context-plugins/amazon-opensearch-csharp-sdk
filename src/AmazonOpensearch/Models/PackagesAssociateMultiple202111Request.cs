using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackagesAssociateMultiple202111Request
{
    /// <summary>
    /// A list of packages and their prerequisites to be associated with a domain.
    /// </summary>
    [JsonPropertyName("PackageList")]
    public required IReadOnlyList<PackageDetailsForAssociation> PackageList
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

    public virtual bool Equals(PackagesAssociateMultiple202111Request? other)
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
