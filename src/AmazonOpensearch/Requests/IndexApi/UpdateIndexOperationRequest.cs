using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the UpdateIndex operation.
/// </summary>
public sealed record UpdateIndexOperationRequest
{
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the index to update.
    /// </summary>
    public required string IndexName { get; init; }

    public OpensearchDomainIndex202111RequestUpdateIndex? Body { get; init; }
}
