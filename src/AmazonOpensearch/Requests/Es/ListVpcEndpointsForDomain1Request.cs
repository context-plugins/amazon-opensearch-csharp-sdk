namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the ListVpcEndpointsForDomain1 operation.
/// </summary>
public sealed record ListVpcEndpointsForDomain1Request
{
    /// <summary>
    /// Name of the ElasticSearch domain whose VPC endpoints are to be listed.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    public string? NextToken { get; init; }
}
