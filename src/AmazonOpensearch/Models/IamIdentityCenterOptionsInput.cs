using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IamIdentityCenterOptionsInput
{
    /// <summary>
    /// Specifies whether IAM Identity Center is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamIdentityCenterInstanceArn")]
    public string? IamIdentityCenterInstanceArn { get; init; }

    /// <summary>
    /// The ARN of the IAM role associated with the IAM Identity Center application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRoleForIdentityCenterApplicationArn")]
    public string? IamRoleForIdentityCenterApplicationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
