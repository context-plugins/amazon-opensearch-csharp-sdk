namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the GetApplication operation.
/// </summary>
public sealed record GetApplicationRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch application to retrieve.
    /// </summary>
    public required string Id { get; init; }
}
