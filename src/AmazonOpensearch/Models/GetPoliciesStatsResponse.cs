using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record GetPoliciesStatsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicyStats")]
    public AccessPolicyStats? AccessPolicyStats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityPolicyStats")]
    public SecurityPolicyStats? SecurityPolicyStats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityConfigStats")]
    public SecurityConfigStats? SecurityConfigStats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LifecyclePolicyStats")]
    public LifecyclePolicyStats? LifecyclePolicyStats { get; init; }

    /// <summary>
    /// The total number of OpenSearch Serverless security policies and configurations in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalPolicyCount")]
    public int? TotalPolicyCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
