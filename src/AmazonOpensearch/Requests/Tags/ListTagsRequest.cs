namespace AmazonOpensearch.Requests.Tags;

/// <summary>
/// The inputs of the ListTags operation.
/// </summary>
public sealed record ListTagsRequest
{
    /// <summary>
    /// Amazon Resource Name (ARN) for the domain, data source, or application to view tags for.
    /// </summary>
    public required string Arn { get; init; }
}
