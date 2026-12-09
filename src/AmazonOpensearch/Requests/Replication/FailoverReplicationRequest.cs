using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Replication;

/// <summary>
/// The inputs of the FailoverReplication operation.
/// </summary>
public sealed record FailoverReplicationRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainReplicationFailover202111Request? Body { get; init; }
}
