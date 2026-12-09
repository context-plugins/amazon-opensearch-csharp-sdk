namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the GetCompatibleVersions operation.
/// </summary>
public sealed record GetCompatibleVersionsRequest
{
    /// <summary>
    /// The name of an existing domain. Provide this parameter to limit the results to a single domain.
    /// </summary>
    public string? DomainName { get; init; }
}
