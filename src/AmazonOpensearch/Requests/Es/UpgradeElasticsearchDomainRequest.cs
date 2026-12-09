using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the UpgradeElasticsearchDomain operation.
/// </summary>
public sealed record UpgradeElasticsearchDomainRequest
{
    public EsUpgradeDomain201511Request? Body { get; init; }
}
