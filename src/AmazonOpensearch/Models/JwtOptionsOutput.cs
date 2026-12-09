using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record JwtOptionsOutput
{
    /// <summary>
    /// True if JWT use is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The key used for matching the JWT subject attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubjectKey")]
    public string? SubjectKey { get; init; }

    /// <summary>
    /// The key used for matching the JWT roles attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolesKey")]
    public string? RolesKey { get; init; }

    /// <summary>
    /// The configured JWKS URL endpoint from which the cluster retrieves public keys to verify JWT requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JwksUrl")]
    public string? JwksUrl { get; init; }

    /// <summary>
    /// The key used to verify the signature of incoming JWT requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicKey")]
    public string? PublicKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
