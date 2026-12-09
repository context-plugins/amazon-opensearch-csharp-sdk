using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionJob;

/// <summary>
/// The inputs of the GetIngestionJob operation.
/// </summary>
public sealed record GetIngestionJobOperationRequest
{
    public required XAmzTargetGetIngestionJob XAmzTarget { get; init; }
}
