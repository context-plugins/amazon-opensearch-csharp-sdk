using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Domain;

/// <summary>
/// The inputs of the ListDomainNames1 operation.
/// </summary>
public sealed record ListDomainNames1Request
{
    /// <summary>
    /// Optional parameter to filter the output by domain engine type. Acceptable values are 'Elasticsearch' and 'OpenSearch'.
    /// </summary>
    public EngineTypeListDomainNames? EngineType { get; init; }
}
