using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackageDetailsForAssociation
{
    /// <summary>
    /// Internal ID of the package that you want to associate with a domain.
    /// </summary>
    [JsonPropertyName("PackageID")]
    public required string PackageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of package IDs that must be linked to the domain before or simultaneously with the package association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrerequisitePackageIDList")]
    public IReadOnlyList<string>? PrerequisitePackageIdList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationConfiguration")]
    public PackageAssociationConfiguration? AssociationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PackageDetailsForAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageId.ValueEquals(other.PackageId)
            && PrerequisitePackageIdList.ValueEquals(other.PrerequisitePackageIdList)
            && AssociationConfiguration.ValueEquals(other.AssociationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageId);
        hash.AddValue(PrerequisitePackageIdList);
        hash.AddValue(AssociationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
