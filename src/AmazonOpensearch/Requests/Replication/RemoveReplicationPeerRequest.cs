using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Replication;

/// <summary>
/// The inputs of the RemoveReplicationPeer operation.
/// </summary>
public sealed record RemoveReplicationPeerRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainReplicationRemovePeer202111Request? Body { get; init; }
}
