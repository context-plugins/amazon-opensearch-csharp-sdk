namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the DeleteIndex operation.
/// </summary>
public sealed record DeleteIndexOperationRequest
{
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the index to delete.
    /// </summary>
    public required string IndexName { get; init; }
}
