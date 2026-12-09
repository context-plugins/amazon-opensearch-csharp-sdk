namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteVpcEndpoint2 operation.
/// </summary>
public sealed record DeleteVpcEndpoint2Request
{
    /// <summary>
    /// The unique identifier of the endpoint.
    /// </summary>
    public required string VpcEndpointId { get; init; }
}
