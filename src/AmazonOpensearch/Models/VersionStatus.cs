using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record VersionStatus
{
    /// <summary>
    /// The OpenSearch or Elasticsearch version for the specified domain.
    /// </summary>
    [JsonPropertyName("Options")]
    public required string Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Status")]
    public required OptionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
