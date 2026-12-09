using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the TagResourceAmazonOpenSearchServiceOperationsApi operation.
/// </summary>
public sealed record TagResourceAmazonOpenSearchServiceOperationsApiRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to tag.
    /// </summary>
    public required string Arn { get; init; }

    public OsisTagResource202211Request? Body { get; init; }
}
