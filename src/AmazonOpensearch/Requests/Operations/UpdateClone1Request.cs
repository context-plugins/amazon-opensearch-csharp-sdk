using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateClone1 operation.
/// </summary>
public sealed record UpdateClone1Request
{
    /// <summary>
    /// The name of the domain that has a cloned blue/green upgrade in progress.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainClone201511Request? Body { get; init; }
}
