namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListInstanceTypeDetails operation.
/// </summary>
public sealed record ListInstanceTypeDetailsRequest
{
    /// <summary>
    /// The version of OpenSearch or Elasticsearch, in the format Elasticsearch_X.Y or OpenSearch_X.Y. Defaults to the latest version of OpenSearch.
    /// </summary>
    public required string EngineVersion { get; init; }

    /// <summary>
    /// The name of the domain.
    /// </summary>
    public string? DomainName { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListInstanceTypeDetails operation returns a nextToken, you can include the returned nextToken in subsequent ListInstanceTypeDetails operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// An optional parameter that specifies the Availability Zones for the domain.
    /// </summary>
    public bool? RetrieveAZs { get; init; }

    /// <summary>
    /// An optional parameter that lists information for a given instance type.
    /// </summary>
    public string? InstanceType { get; init; }
}
