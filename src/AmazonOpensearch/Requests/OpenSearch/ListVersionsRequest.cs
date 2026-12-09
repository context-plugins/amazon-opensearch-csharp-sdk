namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListVersions operation.
/// </summary>
public sealed record ListVersionsRequest
{
    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListVersions operation returns a nextToken, you can include the returned nextToken in subsequent ListVersions operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
