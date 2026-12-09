using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the DetachDataSource operation.
/// </summary>
public sealed record DetachDataSourceRequest
{
    /// <summary>
    /// The unique identifier or name of the OpenSearch application to detach the data source from.
    /// </summary>
    public required string Id { get; init; }

    public OpensearchApplicationDetachDataSource202111Request? Body { get; init; }
}
