using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record IdentityCenterOptions
{
    /// <summary>
    /// Indicates whether IAM Identity Center is enabled for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledAPIAccess")]
    public bool? EnabledApiAccess { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM Identity Center instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterInstanceARN")]
    public string? IdentityCenterInstanceArn { get; init; }

    /// <summary>
    /// The Region of the IAM Identity Center instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterInstanceRegion")]
    public string? IdentityCenterInstanceRegion { get; init; }

    /// <summary>
    /// Specifies the attribute that contains the subject identifier (such as username, user ID, or email) in IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubjectKey")]
    public SubjectKey? SubjectKey { get; init; }

    /// <summary>
    /// Specifies the attribute that contains the backend role identifier (such as group name or group ID) in IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolesKey")]
    public RolesKey? RolesKey { get; init; }

    /// <summary>
    /// The ARN of the IAM Identity Center application that integrates with Amazon OpenSearch Service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterApplicationARN")]
    public string? IdentityCenterApplicationArn { get; init; }

    /// <summary>
    /// The identifier of the IAM Identity Store.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityStoreId")]
    public string? IdentityStoreId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
