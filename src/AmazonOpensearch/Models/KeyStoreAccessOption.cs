using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record KeyStoreAccessOption
{
    /// <summary>
    /// Role ARN to access the KeyStore Key
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyAccessRoleArn")]
    public string? KeyAccessRoleArn { get; init; }

    /// <summary>
    /// This indicates whether Key Store access is enabled
    /// </summary>
    [JsonPropertyName("KeyStoreAccessEnabled")]
    public required bool KeyStoreAccessEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
