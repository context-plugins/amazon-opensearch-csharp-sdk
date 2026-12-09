using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the UntagResourceAmazonOpenSearchServiceOperationsApi operation.
/// </summary>
public sealed record UntagResourceAmazonOpenSearchServiceOperationsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to remove tags from.
    /// </summary>
    public required string Arn { get; init; }

    public OsisUntagResource202211Request? Body { get; init; }
}
