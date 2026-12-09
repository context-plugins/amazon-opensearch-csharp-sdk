using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Replication;

/// <summary>
/// The inputs of the AddReplicationPeer operation.
/// </summary>
public sealed record AddReplicationPeerRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainReplicationAddPeer202111Request? Body { get; init; }
}
