using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record UpdateIamIdentityCenterConfigOptions
{
    /// <summary>
    /// The user attribute for this IAM Identity Center integration. Defaults to UserId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAttribute")]
    public string? UserAttribute { get; init; }

    /// <summary>
    /// The group attribute for this IAM Identity Center integration. Defaults to GroupId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupAttribute")]
    public string? GroupAttribute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
