namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the ListPipelineEndpoints operation.
/// </summary>
public sealed record ListPipelineEndpointsRequest
{
    /// <summary>
    /// The maximum number of pipeline endpoints to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListPipelineEndpoints operation returns a NextToken, you can include the returned NextToken in subsequent ListPipelineEndpoints operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
