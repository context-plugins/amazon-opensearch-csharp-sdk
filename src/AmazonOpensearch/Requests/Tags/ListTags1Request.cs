namespace AmazonOpensearch.Requests.Tags;

/// <summary>
/// The inputs of the ListTags1 operation.
/// </summary>
public sealed record ListTags1Request
{
    /// <summary>
    /// Specify the ARN for the Elasticsearch domain to which the tags are attached that you want to view.
    /// </summary>
    public required string Arn { get; init; }
}
