namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListVpcEndpointsForDomain operation.
/// </summary>
public sealed record ListVpcEndpointsForDomainRequest
{
    /// <summary>
    /// The name of the domain to list associated VPC endpoints for.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// If your initial ListEndpointsForDomain operation returns a nextToken, you can include the returned nextToken in subsequent ListEndpointsForDomain operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
