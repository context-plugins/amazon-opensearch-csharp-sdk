namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteDomain operation.
/// </summary>
public sealed record DeleteDomainRequest
{
    /// <summary>
    /// The name of the domain you want to permanently delete.
    /// </summary>
    public required string DomainName { get; init; }
}
