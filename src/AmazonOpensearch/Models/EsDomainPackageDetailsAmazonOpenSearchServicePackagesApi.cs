using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsDomainPackageDetailsAmazonOpenSearchServicePackagesApi
{
    /// <summary>
    /// Internal ID of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageID")]
    public string? PackageId { get; init; }

    /// <summary>
    /// User specified name of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageName")]
    public string? PackageName { get; init; }

    /// <summary>
    /// Currently supports only TXT-DICTIONARY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageType")]
    public PackageTypeWithoutZipplugin? PackageType { get; init; }

    /// <summary>
    /// Timestamp of the most-recent update to the association status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// Name of the domain you've associated a package with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// State of the association. Values are ASSOCIATING/ASSOCIATION_FAILED/ACTIVE/DISSOCIATING/DISSOCIATION_FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainPackageStatus")]
    public DomainPackageStatusEsDomainPackageDetails? DomainPackageStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageVersion")]
    public string? PackageVersion { get; init; }

    /// <summary>
    /// The relative path on Amazon ES nodes, which can be used as synonym_path when the package is synonym file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferencePath")]
    public string? ReferencePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public EsErrorDetails? ErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
