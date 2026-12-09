using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the UpgradeDomain operation.
/// </summary>
public sealed record UpgradeDomainRequest
{
    public OpensearchUpgradeDomain202111Request? Body { get; init; }
}
