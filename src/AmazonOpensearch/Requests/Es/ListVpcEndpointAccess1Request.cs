namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListVpcEndpointAccess1 operation.
/// </summary>
public sealed record ListVpcEndpointAccess1Request
{
    /// <summary>
    /// The name of the OpenSearch Service domain to retrieve access information for.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
