namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListVpcEndpointAccess operation.
/// </summary>
public sealed record ListVpcEndpointAccessRequest
{
    /// <summary>
    /// The name of the OpenSearch Service domain to retrieve access information for.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// If your initial ListVpcEndpointAccess operation returns a nextToken, you can include the returned nextToken in subsequent ListVpcEndpointAccess operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
