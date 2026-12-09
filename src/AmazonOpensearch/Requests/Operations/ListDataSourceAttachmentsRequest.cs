using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the ListDataSourceAttachments operation.
/// </summary>
public sealed record ListDataSourceAttachmentsRequest
{
    /// <summary>
    /// The unique identifier or name of the OpenSearch application to list attachments for.
    /// </summary>
    public required string Id { get; init; }

    public OpensearchApplicationListDataSourceAttachments202111Request? Body { get; init; }
}
