using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsAdvancedSecurityOptions
{
    /// <summary>
    /// True if advanced security is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// True if the internal user database is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternalUserDatabaseEnabled")]
    public bool? InternalUserDatabaseEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMLOptions")]
    public EsSamlOptionsOutput? SamlOptions { get; init; }

    /// <summary>
    /// Specifies the Anonymous Auth Disable Date when Anonymous Auth is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnonymousAuthDisableDate")]
    public DateTimeOffset? AnonymousAuthDisableDate { get; init; }

    /// <summary>
    /// True if Anonymous auth is enabled. Anonymous auth can be enabled only when AdvancedSecurity is enabled on existing domains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnonymousAuthEnabled")]
    public bool? AnonymousAuthEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
