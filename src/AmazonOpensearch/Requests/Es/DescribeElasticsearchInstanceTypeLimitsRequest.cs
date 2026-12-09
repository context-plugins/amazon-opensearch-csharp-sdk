using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeElasticsearchInstanceTypeLimits operation.
/// </summary>
public sealed record DescribeElasticsearchInstanceTypeLimitsRequest
{
    /// <summary>
    /// The instance type for an Elasticsearch cluster for which Elasticsearch Limits are needed.
    /// </summary>
    public required InstanceTypeDescribeElasticsearchInstanceTypeLimits InstanceType { get; init; }

    /// <summary>
    /// Version of Elasticsearch for which Limits are needed.
    /// </summary>
    public required string ElasticsearchVersion { get; init; }

    /// <summary>
    /// DomainName represents the name of the Domain that we are trying to modify. This should be present only if we are querying for Elasticsearch Limits for existing domain.
    /// </summary>
    public string? DomainName { get; init; }
}
