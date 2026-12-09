using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DomainPackageDetails
{
    /// <summary>
    /// Internal ID of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageID")]
    public string? PackageId { get; init; }

    /// <summary>
    /// User-specified name of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageName")]
    public string? PackageName { get; init; }

    /// <summary>
    /// The type of package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageType")]
    public PackageType? PackageType { get; init; }

    /// <summary>
    /// Timestamp of the most recent update to the package association status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// Name of the domain that the package is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// State of the association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainPackageStatus")]
    public DomainPackageStatus? DomainPackageStatus { get; init; }

    /// <summary>
    /// The current version of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageVersion")]
    public string? PackageVersion { get; init; }

    /// <summary>
    /// A list of package IDs that must be associated with the domain before or with the package can be associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrerequisitePackageIDList")]
    public IReadOnlyList<string>? PrerequisitePackageIdList { get; init; }

    /// <summary>
    /// The relative path of the package on the OpenSearch Service cluster nodes. This is synonym_path when the package is for synonym files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferencePath")]
    public string? ReferencePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public ErrorDetails? ErrorDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociationConfiguration")]
    public PackageAssociationConfiguration? AssociationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainPackageDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageId.ValueEquals(other.PackageId)
            && PackageName.ValueEquals(other.PackageName)
            && PackageType.ValueEquals(other.PackageType)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && DomainName.ValueEquals(other.DomainName)
            && DomainPackageStatus.ValueEquals(other.DomainPackageStatus)
            && PackageVersion.ValueEquals(other.PackageVersion)
            && PrerequisitePackageIdList.ValueEquals(other.PrerequisitePackageIdList)
            && ReferencePath.ValueEquals(other.ReferencePath)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && AssociationConfiguration.ValueEquals(other.AssociationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageId);
        hash.AddValue(PackageName);
        hash.AddValue(PackageType);
        hash.AddValue(LastUpdated);
        hash.AddValue(DomainName);
        hash.AddValue(DomainPackageStatus);
        hash.AddValue(PackageVersion);
        hash.AddValue(PrerequisitePackageIdList);
        hash.AddValue(ReferencePath);
        hash.AddValue(ErrorDetails);
        hash.AddValue(AssociationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
