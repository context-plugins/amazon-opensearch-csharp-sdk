namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the GetIndex operation.
/// </summary>
public sealed record GetIndexOperationRequest
{
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the index to retrieve information about.
    /// </summary>
    public required string IndexName { get; init; }
}
