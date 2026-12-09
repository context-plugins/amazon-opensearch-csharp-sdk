namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the ListPipelineEndpointConnections operation.
/// </summary>
public sealed record ListPipelineEndpointConnectionsRequest
{
    /// <summary>
    /// The maximum number of pipeline endpoint connections to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListPipelineEndpointConnections operation returns a nextToken, you can include the returned nextToken in subsequent ListPipelineEndpointConnections operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
