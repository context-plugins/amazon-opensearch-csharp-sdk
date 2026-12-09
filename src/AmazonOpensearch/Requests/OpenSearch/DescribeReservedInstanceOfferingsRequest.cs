namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeReservedInstanceOfferings operation.
/// </summary>
public sealed record DescribeReservedInstanceOfferingsRequest
{
    /// <summary>
    /// The Reserved Instance identifier filter value. Use this parameter to show only the available instance types that match the specified reservation identifier.
    /// </summary>
    public string? OfferingId { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial DescribeReservedInstanceOfferings operation returns a nextToken, you can include the returned nextToken in subsequent DescribeReservedInstanceOfferings operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
