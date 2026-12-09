using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IamIdentityCenterConfigOptions
{
    /// <summary>
    /// The ARN of the IAM Identity Center instance used to integrate with OpenSearch Serverless.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceArn")]
    public string? InstanceArn { get; init; }

    /// <summary>
    /// The ARN of the IAM Identity Center application used to integrate with OpenSearch Serverless.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationArn")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// The name of the IAM Identity Center application used to integrate with OpenSearch Serverless.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    /// <summary>
    /// The description of the IAM Identity Center application used to integrate with OpenSearch Serverless.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationDescription")]
    public string? ApplicationDescription { get; init; }

    /// <summary>
    /// The user attribute for this IAM Identity Center integration. Defaults to UserId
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
