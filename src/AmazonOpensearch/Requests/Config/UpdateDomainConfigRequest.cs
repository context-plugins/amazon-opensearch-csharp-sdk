using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the UpdateDomainConfig operation.
/// </summary>
public sealed record UpdateDomainConfigRequest
{
    /// <summary>
    /// The name of the domain that you're updating.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainConfig202111Request? Body { get; init; }
}
