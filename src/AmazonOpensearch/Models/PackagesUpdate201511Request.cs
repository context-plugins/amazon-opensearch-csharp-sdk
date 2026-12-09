using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackagesUpdate201511Request
{
    /// <summary>
    /// Unique identifier for the package.
    /// </summary>
    [JsonPropertyName("PackageID")]
    public required string PackageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("PackageSource")]
    public required EsPackageSource PackageSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// New description of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageDescription")]
    public string? PackageDescription { get; init; }

    /// <summary>
    /// An info message for the new version which will be shown as part of GetPackageVersionHistoryResponse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommitMessage")]
    public string? CommitMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
