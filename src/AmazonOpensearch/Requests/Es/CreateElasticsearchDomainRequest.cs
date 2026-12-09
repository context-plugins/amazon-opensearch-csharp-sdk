using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the CreateElasticsearchDomain operation.
/// </summary>
public sealed record CreateElasticsearchDomainRequest
{
    public EsDomain201511Request? Body { get; init; }
}
