using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the TagResource2 operation.
/// </summary>
public sealed record TagResource2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to tag.
    /// </summary>
    public required string Arn { get; init; }

    public OsisTagResource202211Request? Body { get; init; }
}
