using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record SamlConfigOptions
{
    /// <summary>
    /// The XML IdP metadata file generated from your identity provider.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required string Metadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A user attribute for this SAML integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAttribute")]
    public string? UserAttribute { get; init; }

    /// <summary>
    /// The group attribute for this SAML integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupAttribute")]
    public string? GroupAttribute { get; init; }

    /// <summary>
    /// Custom entity ID attribute to override the default entity ID for this SAML integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openSearchServerlessEntityId")]
    public string? OpenSearchServerlessEntityId { get; init; }

    /// <summary>
    /// The session timeout, in minutes. Default is 60 minutes (12 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionTimeout")]
    public int? SessionTimeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
