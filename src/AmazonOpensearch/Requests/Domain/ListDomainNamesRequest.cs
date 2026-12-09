using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Domain;

/// <summary>
/// The inputs of the ListDomainNames operation.
/// </summary>
public sealed record ListDomainNamesRequest
{
    /// <summary>
    /// Filters the output by domain engine type.
    /// </summary>
    public EngineTypeListDomainNames? EngineType { get; init; }
}
