using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record LogPublishingOption
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch Logs group to publish logs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogsLogGroupArn")]
    public string? CloudWatchLogsLogGroupArn { get; init; }

    /// <summary>
    /// Whether the log should be published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
