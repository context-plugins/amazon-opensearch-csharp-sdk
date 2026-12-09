using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the AuthorizeVpcEndpointAccess1 operation.
/// </summary>
public sealed record AuthorizeVpcEndpointAccess1Request
{
    /// <summary>
    /// The name of the OpenSearch Service domain to provide access to.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainAuthorizeVpcEndpointAccess201511Request? Body { get; init; }
}
