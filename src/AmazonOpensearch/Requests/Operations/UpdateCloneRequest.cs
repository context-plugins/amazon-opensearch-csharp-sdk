using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateClone operation.
/// </summary>
public sealed record UpdateCloneRequest
{
    /// <summary>
    /// The name of the domain that has a cloned blue/green upgrade in progress.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainClone202111Request? Body { get; init; }
}
