using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionJob;

/// <summary>
/// The inputs of the CreateIngestionJob operation.
/// </summary>
public sealed record CreateIngestionJobOperationRequest
{
    public required XAmzTargetCreateIngestionJob XAmzTarget { get; init; }
}
