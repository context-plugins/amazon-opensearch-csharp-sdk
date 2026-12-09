using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record VectorOptions
{
    /// <summary>
    /// Specifies whether serverless vector acceleration is enabled for the collection.
    /// </summary>
    [JsonPropertyName("ServerlessVectorAcceleration")]
    public required string ServerlessVectorAcceleration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
