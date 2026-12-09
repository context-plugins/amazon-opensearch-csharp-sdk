using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PackageDetails
{
    /// <summary>
    /// The unique identifier of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageID")]
    public string? PackageId { get; init; }

    /// <summary>
    /// The user-specified name of the package.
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
    /// User-specified description of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageDescription")]
    public string? PackageDescription { get; init; }

    /// <summary>
    /// The current status of the package. The available options are AVAILABLE, COPYING, COPY_FAILED, VALIDATNG, VALIDATION_FAILED, DELETING, and DELETE_FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageStatus")]
    public PackageStatus? PackageStatus { get; init; }

    /// <summary>
    /// The timestamp when the package was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Date and time when the package was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The package version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailablePackageVersion")]
    public string? AvailablePackageVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public ErrorDetails? ErrorDetails { get; init; }

    /// <summary>
    /// Version of OpenSearch or Elasticsearch, in the format Elasticsearch_X.Y or OpenSearch_X.Y. Defaults to the latest version of OpenSearch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailablePluginProperties")]
    public PluginProperties? AvailablePluginProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailablePackageConfiguration")]
    public PackageConfiguration? AvailablePackageConfiguration { get; init; }

    /// <summary>
    /// A list of users who are allowed to view and associate the package. This field is only visible to the owner of a package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowListedUserList")]
    public IReadOnlyList<string>? AllowListedUserList { get; init; }

    /// <summary>
    /// The owner of the package who is allowed to create and update a package and add users to the package scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageOwner")]
    public string? PackageOwner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageVendingOptions")]
    public PackageVendingOptions? PackageVendingOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageEncryptionOptions")]
    public PackageEncryptionOptions? PackageEncryptionOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PackageDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageId.ValueEquals(other.PackageId)
            && PackageName.ValueEquals(other.PackageName)
            && PackageType.ValueEquals(other.PackageType)
            && PackageDescription.ValueEquals(other.PackageDescription)
            && PackageStatus.ValueEquals(other.PackageStatus)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && AvailablePackageVersion.ValueEquals(other.AvailablePackageVersion)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AvailablePluginProperties.ValueEquals(other.AvailablePluginProperties)
            && AvailablePackageConfiguration.ValueEquals(other.AvailablePackageConfiguration)
            && AllowListedUserList.ValueEquals(other.AllowListedUserList)
            && PackageOwner.ValueEquals(other.PackageOwner)
            && PackageVendingOptions.ValueEquals(other.PackageVendingOptions)
            && PackageEncryptionOptions.ValueEquals(other.PackageEncryptionOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageId);
        hash.AddValue(PackageName);
        hash.AddValue(PackageType);
        hash.AddValue(PackageDescription);
        hash.AddValue(PackageStatus);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(AvailablePackageVersion);
        hash.AddValue(ErrorDetails);
        hash.AddValue(EngineVersion);
        hash.AddValue(AvailablePluginProperties);
        hash.AddValue(AvailablePackageConfiguration);
        hash.AddValue(AllowListedUserList);
        hash.AddValue(PackageOwner);
        hash.AddValue(PackageVendingOptions);
        hash.AddValue(PackageEncryptionOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
