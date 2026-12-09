using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDataSourceAttachment operation.
/// </summary>
public sealed record DescribeDataSourceAttachmentRequest
{
    /// <summary>
    /// The unique identifier or name of the OpenSearch application.
    /// </summary>
    public required string Id { get; init; }

    public OpensearchApplicationDescribeDataSourceAttachment202111Request? Body { get; init; }
}
