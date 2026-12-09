using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the InsightFeedback operation.
/// </summary>
public sealed record InsightFeedbackRequest
{
    public OpensearchInsightFeedback202111Request? Body { get; init; }
}
