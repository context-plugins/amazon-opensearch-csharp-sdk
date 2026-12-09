namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DeleteVpcEndpoint operation.
/// </summary>
public sealed record DeleteVpcEndpointRequest
{
    /// <summary>
    /// The unique identifier of the endpoint to be deleted.
    /// </summary>
    public required string VpcEndpointId { get; init; }
}
