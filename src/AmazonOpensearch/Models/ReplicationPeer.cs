using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ReplicationPeer
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the peer domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerDomainArn")]
    public string? PeerDomainArn { get; init; }

    /// <summary>
    /// The peer's role in the relationship, either PRIMARY or SECONDARY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerRole")]
    public PeerRole? PeerRole { get; init; }

    /// <summary>
    /// The state of the relationship: PENDING_SETUP - replication is being established. ACTIVE - replication is running. SWITCHING_OVER - a planned promotion is in progress. FAILING_OVER - an unplanned promotion is in progress. PENDING_REMOVAL - replication is being stopped. DETACHED - the relationship has ended. EJECTED - a failover promoted the other domain. The former primary keeps the data it had when it was ejected and stays read-only until you remove the peer, or discard that data and pair again. FAILED - setup or teardown could not complete. You can still remove the relationship. A relationshi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusReplicationPeer? Status { get; init; }

    /// <summary>
    /// An explanation of why the relationship is in its current state, when more detail is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
