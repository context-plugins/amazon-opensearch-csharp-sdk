using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record MasterUserOptions
{
    /// <summary>
    /// Amazon Resource Name (ARN) for the master user. Only specify if InternalUserDatabaseEnabled is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserARN")]
    public string? MasterUserArn { get; init; }

    /// <summary>
    /// User name for the master user. Only specify if InternalUserDatabaseEnabled is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserName")]
    public string? MasterUserName { get; init; }

    /// <summary>
    /// Password for the master user. Only specify if InternalUserDatabaseEnabled is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
