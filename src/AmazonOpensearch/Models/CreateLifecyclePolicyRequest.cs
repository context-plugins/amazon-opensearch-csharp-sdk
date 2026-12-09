using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateLifecyclePolicyRequest
{
    /// <summary>
    /// The type of lifecycle policy.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the lifecycle policy.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The JSON policy document to use as the content for the lifecycle policy.
    /// </summary>
    [JsonPropertyName("policy")]
    public required string Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
