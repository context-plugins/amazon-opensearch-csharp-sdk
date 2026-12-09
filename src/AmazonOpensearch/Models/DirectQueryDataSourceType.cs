using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DirectQueryDataSourceType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLog")]
    public CloudWatchDirectQueryDataSource? CloudWatchLog { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityLake")]
    public SecurityLakeDirectQueryDataSource? SecurityLake { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prometheus")]
    public PrometheusDirectQueryDataSource? Prometheus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
