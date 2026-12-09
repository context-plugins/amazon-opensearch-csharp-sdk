using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IamIdentityCenterOptions
{
    /// <summary>
    /// Indicates whether IAM Identity Center is enabled for the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamIdentityCenterInstanceArn")]
    public string? IamIdentityCenterInstanceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role assigned to the IAM Identity Center application for the OpenSearch application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamRoleForIdentityCenterApplicationArn")]
    public string? IamRoleForIdentityCenterApplicationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamIdentityCenterApplicationArn")]
    public string? IamIdentityCenterApplicationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
