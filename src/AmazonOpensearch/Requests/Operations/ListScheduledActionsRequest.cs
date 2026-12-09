namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the ListScheduledActions operation.
/// </summary>
public sealed record ListScheduledActionsRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListScheduledActions operation returns a nextToken, you can include the returned nextToken in subsequent ListScheduledActions operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
