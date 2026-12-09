namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the GetCompatibleElasticsearchVersions operation.
/// </summary>
public sealed record GetCompatibleElasticsearchVersionsRequest
{
    public string? DomainName { get; init; }
}
