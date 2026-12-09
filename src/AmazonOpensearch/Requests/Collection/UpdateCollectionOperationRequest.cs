using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Collection;

/// <summary>
/// The inputs of the UpdateCollection operation.
/// </summary>
public sealed record UpdateCollectionOperationRequest
{
    public required XAmzTargetUpdateCollection XAmzTarget { get; init; }
}
