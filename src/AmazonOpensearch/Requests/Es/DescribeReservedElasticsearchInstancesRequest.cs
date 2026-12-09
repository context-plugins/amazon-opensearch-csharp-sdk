namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeReservedElasticsearchInstances operation.
/// </summary>
public sealed record DescribeReservedElasticsearchInstancesRequest
{
    /// <summary>
    /// The reserved instance identifier filter value. Use this parameter to show only the reservation that matches the specified reserved Elasticsearch instance ID.
    /// </summary>
    public string? ReservationId { get; init; }

    /// <summary>
    /// Set this value to limit the number of results returned. If not specified, defaults to 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// NextToken should be sent in case if earlier API call produced result containing NextToken. It is used for pagination.
    /// </summary>
    public string? NextToken { get; init; }
}
