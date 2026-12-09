using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PackageConfiguration
{
    /// <summary>
    /// The license requirements for the package.
    /// </summary>
    [JsonPropertyName("LicenseRequirement")]
    public required LicenseRequirement LicenseRequirement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relative file path for the license associated with the package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseFilepath")]
    public string? LicenseFilepath { get; init; }

    /// <summary>
    /// The configuration requirements for the package.
    /// </summary>
    [JsonPropertyName("ConfigurationRequirement")]
    public required ConfigurationRequirement ConfigurationRequirement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This indicates whether a B/G deployment is required for updating the configuration that the plugin is prerequisite for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiresRestartForConfigurationUpdate")]
    public bool? RequiresRestartForConfigurationUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
