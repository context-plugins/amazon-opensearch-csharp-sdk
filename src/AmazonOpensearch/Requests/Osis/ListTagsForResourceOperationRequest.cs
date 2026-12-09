namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline to retrieve tags for.
    /// </summary>
    public required string Arn { get; init; }
}
