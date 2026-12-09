using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListInsights operation.
/// </summary>
public sealed record ListInsightsRequest
{
    public OpensearchInsights202111Request? Body { get; init; }
}
