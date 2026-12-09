using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the UpdateElasticsearchDomainConfig2 operation.
/// </summary>
public sealed record UpdateElasticsearchDomainConfig2Request
{
    /// <summary>
    /// The name of the Elasticsearch domain that you are updating.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainConfig201511RequestAmazonOpenSearchServiceEsApi? Body { get; init; }
}
