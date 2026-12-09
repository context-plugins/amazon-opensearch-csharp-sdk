using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionJob;

/// <summary>
/// The inputs of the ListIngestionJobs operation.
/// </summary>
public sealed record ListIngestionJobsOperationRequest
{
    public required XAmzTargetListIngestionJobs XAmzTarget { get; init; }
}
