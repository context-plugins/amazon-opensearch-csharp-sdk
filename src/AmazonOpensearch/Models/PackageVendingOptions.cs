using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PackageVendingOptions
{
    /// <summary>
    /// Indicates whether the package vending feature is enabled, allowing the package to be used by other users.
    /// </summary>
    [JsonPropertyName("VendingEnabled")]
    public required bool VendingEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
