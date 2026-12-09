namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListVpcEndpoints2 operation.
/// </summary>
public sealed record ListVpcEndpoints2Request
{
    /// <summary>
    /// If your initial ListVpcEndpoints operation returns a nextToken, you can include the returned nextToken in subsequent ListVpcEndpoints operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
