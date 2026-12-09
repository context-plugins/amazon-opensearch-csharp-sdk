using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the UntagResource2 operation.
/// </summary>
public sealed record UntagResource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to remove tags from.
    /// </summary>
    public required string Arn { get; init; }

    public OsisUntagResource202211Request? Body { get; init; }
}
