using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Replication;

/// <summary>
/// The inputs of the SwitchoverReplication operation.
/// </summary>
public sealed record SwitchoverReplicationRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainReplicationSwitchover202111Request? Body { get; init; }
}
