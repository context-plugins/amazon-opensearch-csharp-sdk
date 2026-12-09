using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record FailoverReplicationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain being promoted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainArn")]
    public string? DomainArn { get; init; }

    /// <summary>
    /// The state of the replication relationship. This is FAILING_OVER while the promotion is in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusFailoverReplicationResponse? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
