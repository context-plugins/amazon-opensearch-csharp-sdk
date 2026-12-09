namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the ListPipelines operation.
/// </summary>
public sealed record ListPipelinesRequest
{
    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListPipelines operation returns a nextToken, you can include the returned nextToken in subsequent ListPipelines operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
