using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeInsightDetails operation.
/// </summary>
public sealed record DescribeInsightDetailsRequest
{
    public OpensearchInsightDetails202111Request? Body { get; init; }
}
