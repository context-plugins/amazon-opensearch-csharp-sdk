using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the UpdateVpcEndpoint operation.
/// </summary>
public sealed record UpdateVpcEndpointRequest
{
    public EsVpcEndpointsUpdate201511Request? Body { get; init; }
}
