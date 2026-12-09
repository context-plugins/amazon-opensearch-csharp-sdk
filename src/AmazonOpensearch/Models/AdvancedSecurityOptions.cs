using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record AdvancedSecurityOptions
{
    /// <summary>
    /// True if fine-grained access control is enabled.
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
    public SamlOptionsOutput? SamlOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JWTOptions")]
    public JwtOptionsOutput? JwtOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IAMFederationOptions")]
    public IamFederationOptionsOutput? IamFederationOptions { get; init; }

    /// <summary>
    /// Date and time when the migration period will be disabled. Only necessary when enabling fine-grained access control on an existing domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnonymousAuthDisableDate")]
    public DateTimeOffset? AnonymousAuthDisableDate { get; init; }

    /// <summary>
    /// True if a 30-day migration period is enabled, during which administrators can create role mappings. Only necessary when enabling fine-grained access control on an existing domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnonymousAuthEnabled")]
    public bool? AnonymousAuthEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
