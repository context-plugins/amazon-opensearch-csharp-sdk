using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record RemoveReplicationPeerResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain that is no longer replicating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainArn")]
    public string? DomainArn { get; init; }

    /// <summary>
    /// The state of the replication relationship. This is PENDING_REMOVAL while replication is being stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusRemoveReplicationPeerResponse? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
