namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch application to delete.
    /// </summary>
    public required string Id { get; init; }
}
