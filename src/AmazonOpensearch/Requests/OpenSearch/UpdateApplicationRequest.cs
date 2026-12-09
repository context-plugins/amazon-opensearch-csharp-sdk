using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationRequest
{
    /// <summary>
    /// The unique identifier for the OpenSearch application to be updated.
    /// </summary>
    public required string Id { get; init; }

    public OpensearchApplication202111RequestUpdateApplication? Body { get; init; }
}
