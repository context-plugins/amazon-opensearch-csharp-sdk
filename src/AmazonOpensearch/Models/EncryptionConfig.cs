using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EncryptionConfig
{
    /// <summary>
    /// Indicates whether to use an Amazon Web Services-owned key for encryption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aWSOwnedKey")]
    public bool? AWsOwnedKey { get; init; }

    /// <summary>
    /// The ARN of the Amazon Web Services Key Management Service key used to encrypt the collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
