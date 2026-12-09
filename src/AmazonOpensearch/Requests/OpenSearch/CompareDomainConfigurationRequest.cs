using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the CompareDomainConfiguration operation.
/// </summary>
public sealed record CompareDomainConfigurationRequest
{
    public OpensearchCompareDomainConfiguration202111Request? Body { get; init; }
}
