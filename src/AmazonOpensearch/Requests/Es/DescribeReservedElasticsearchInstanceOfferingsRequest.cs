namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeReservedElasticsearchInstanceOfferings operation.
/// </summary>
public sealed record DescribeReservedElasticsearchInstanceOfferingsRequest
{
    /// <summary>
    /// The offering identifier filter value. Use this parameter to show only the available offering that matches the specified reservation identifier.
    /// </summary>
    public string? OfferingId { get; init; }

    /// <summary>
    /// Set this value to limit the number of results returned. If not specified, defaults to 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// NextToken should be sent in case if earlier API call produced result containing NextToken. It is used for pagination.
    /// </summary>
    public string? NextToken { get; init; }
}
