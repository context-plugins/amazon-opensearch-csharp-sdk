using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchDefaultApplicationSetting202111Request
{
    [JsonPropertyName("applicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set to true to set the specified ARN as the default application. Set to false to clear the default application.
    /// </summary>
    [JsonPropertyName("setAsDefault")]
    public required bool SetAsDefault { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
