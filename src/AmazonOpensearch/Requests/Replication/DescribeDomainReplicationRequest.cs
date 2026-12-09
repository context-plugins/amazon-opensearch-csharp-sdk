namespace AmazonOpensearch.Requests.Replication;

/// <summary>
/// The inputs of the DescribeDomainReplication operation.
/// </summary>
public sealed record DescribeDomainReplicationRequest
{
    public required string DomainName { get; init; }
}
