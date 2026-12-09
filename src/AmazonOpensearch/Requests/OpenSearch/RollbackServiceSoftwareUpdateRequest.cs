using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the RollbackServiceSoftwareUpdate operation.
/// </summary>
public sealed record RollbackServiceSoftwareUpdateRequest
{
    public OpensearchServiceSoftwareUpdateRollback202111Request? Body { get; init; }
}
