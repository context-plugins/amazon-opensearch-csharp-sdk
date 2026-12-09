using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the RevokeVpcEndpointAccess operation.
/// </summary>
public sealed record RevokeVpcEndpointAccessRequest
{
    /// <summary>
    /// The name of the OpenSearch Service domain.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainRevokeVpcEndpointAccess202111Request? Body { get; init; }
}
