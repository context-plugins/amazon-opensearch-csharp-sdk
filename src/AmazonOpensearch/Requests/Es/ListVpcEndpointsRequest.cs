namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListVpcEndpoints operation.
/// </summary>
public sealed record ListVpcEndpointsRequest
{
    /// <summary>
    /// Identifier to allow retrieval of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
