using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsMasterUserOptions
{
    /// <summary>
    /// ARN for the master user (if IAM is enabled).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserARN")]
    public string? MasterUserArn { get; init; }

    /// <summary>
    /// The master user's username, which is stored in the Amazon Elasticsearch Service domain's internal database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserName")]
    public string? MasterUserName { get; init; }

    /// <summary>
    /// The master user's password, which is stored in the Amazon Elasticsearch Service domain's internal database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterUserPassword")]
    public string? MasterUserPassword { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
