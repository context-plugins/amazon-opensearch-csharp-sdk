using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the UpdateElasticsearchDomainConfig operation.
/// </summary>
public sealed record UpdateElasticsearchDomainConfigRequest
{
    /// <summary>
    /// The name of the Elasticsearch domain that you are updating.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainConfig201511Request? Body { get; init; }
}
