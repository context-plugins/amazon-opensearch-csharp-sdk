using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the AttachDataSource operation.
/// </summary>
public sealed record AttachDataSourceRequest
{
    /// <summary>
    /// The unique identifier or name of the OpenSearch application to attach the data source to. This is the same identifier used with UpdateApplication, GetApplication, and DeleteApplication.
    /// </summary>
    public required string Id { get; init; }

    public OpensearchApplicationAttachDataSource202111Request? Body { get; init; }
}
