using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the CreateVpcEndpoint operation.
/// </summary>
public sealed record CreateVpcEndpointRequest
{
    public EsVpcEndpoints201511Request? Body { get; init; }
}
