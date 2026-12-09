using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the AuthorizeVpcEndpointAccess operation.
/// </summary>
public sealed record AuthorizeVpcEndpointAccessRequest
{
    /// <summary>
    /// The name of the OpenSearch Service domain to provide access to.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainAuthorizeVpcEndpointAccess202111Request? Body { get; init; }
}
