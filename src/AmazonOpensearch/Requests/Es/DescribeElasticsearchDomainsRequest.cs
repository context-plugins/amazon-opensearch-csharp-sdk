using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeElasticsearchDomains operation.
/// </summary>
public sealed record DescribeElasticsearchDomainsRequest
{
    public EsDomainInfo201511Request? Body { get; init; }
}
