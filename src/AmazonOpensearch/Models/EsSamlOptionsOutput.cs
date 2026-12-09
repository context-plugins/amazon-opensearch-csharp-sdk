using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsSamlOptionsOutput
{
    /// <summary>
    /// True if SAML is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Idp")]
    public EsSamlIdp? Idp { get; init; }

    /// <summary>
    /// The key used for matching the SAML Subject attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubjectKey")]
    public string? SubjectKey { get; init; }

    /// <summary>
    /// The key used for matching the SAML Roles attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolesKey")]
    public string? RolesKey { get; init; }

    /// <summary>
    /// The duration, in minutes, after which a user session becomes inactive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionTimeoutMinutes")]
    public int? SessionTimeoutMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
