using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the ListDomainMaintenances operation.
/// </summary>
public sealed record ListDomainMaintenancesRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the action.
    /// </summary>
    public ActionListDomainMaintenances? Action { get; init; }

    /// <summary>
    /// The status of the action.
    /// </summary>
    public StatusListDomainMaintenances? Status { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListDomainMaintenances operation returns a nextToken, include the returned nextToken in subsequent ListDomainMaintenances operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
