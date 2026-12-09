using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeDomains operation.
/// </summary>
public sealed record DescribeDomainsRequest
{
    public OpensearchDomainInfo202111Request? Body { get; init; }
}
