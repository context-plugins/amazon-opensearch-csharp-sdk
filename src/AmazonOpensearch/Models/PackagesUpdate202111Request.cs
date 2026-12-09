using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackagesUpdate202111Request
{
    /// <summary>
    /// The unique identifier for the package.
    /// </summary>
    [JsonPropertyName("PackageID")]
    public required string PackageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("PackageSource")]
    public required PackageSource PackageSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new description of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageDescription")]
    public string? PackageDescription { get; init; }

    /// <summary>
    /// Commit message for the updated file, which is shown as part of GetPackageVersionHistoryResponse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommitMessage")]
    public string? CommitMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageConfiguration")]
    public PackageConfiguration? PackageConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageEncryptionOptions")]
    public PackageEncryptionOptions? PackageEncryptionOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
