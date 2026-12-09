using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the RevokeVpcEndpointAccess1 operation.
/// </summary>
public sealed record RevokeVpcEndpointAccess1Request
{
    /// <summary>
    /// The name of the OpenSearch Service domain.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainRevokeVpcEndpointAccess201511Request? Body { get; init; }
}
