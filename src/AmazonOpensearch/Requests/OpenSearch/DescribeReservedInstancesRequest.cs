namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeReservedInstances operation.
/// </summary>
public sealed record DescribeReservedInstancesRequest
{
    /// <summary>
    /// The reserved instance identifier filter value. Use this parameter to show only the reservation that matches the specified reserved OpenSearch instance ID.
    /// </summary>
    public string? ReservationId { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial DescribeReservedInstances operation returns a nextToken, you can include the returned nextToken in subsequent DescribeReservedInstances operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
