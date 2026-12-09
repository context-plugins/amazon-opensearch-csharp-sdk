using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionJob;

/// <summary>
/// The inputs of the CancelIngestionJob operation.
/// </summary>
public sealed record CancelIngestionJobOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceIngestionJobApi XAmzTarget { get; init; }
}
