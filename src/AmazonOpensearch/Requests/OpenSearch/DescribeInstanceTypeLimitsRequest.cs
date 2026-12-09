using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeInstanceTypeLimits operation.
/// </summary>
public sealed record DescribeInstanceTypeLimitsRequest
{
    /// <summary>
    /// The OpenSearch Service instance type for which you need limit information.
    /// </summary>
    public required InstanceTypeDescribeInstanceTypeLimits InstanceType { get; init; }

    /// <summary>
    /// Version of OpenSearch or Elasticsearch, in the format Elasticsearch_X.Y or OpenSearch_X.Y. Defaults to the latest version of OpenSearch.
    /// </summary>
    public required string EngineVersion { get; init; }

    /// <summary>
    /// The name of the domain. Only specify if you need the limits for an existing domain.
    /// </summary>
    public string? DomainName { get; init; }
}
