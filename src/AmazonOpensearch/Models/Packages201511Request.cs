using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record Packages201511Request
{
    /// <summary>
    /// Unique identifier for the package.
    /// </summary>
    [JsonPropertyName("PackageName")]
    public required string PackageName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of package. Currently supports only TXT-DICTIONARY.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("PackageType")]
    public string PackageType { get; private init; } = "TXT-DICTIONARY";

    /// <summary>
    /// Description of the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageDescription")]
    public string? PackageDescription { get; init; }

    [JsonPropertyName("PackageSource")]
    public required EsPackageSource PackageSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
