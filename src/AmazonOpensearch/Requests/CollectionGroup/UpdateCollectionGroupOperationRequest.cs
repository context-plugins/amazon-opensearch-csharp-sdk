using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.CollectionGroup;

/// <summary>
/// The inputs of the UpdateCollectionGroup operation.
/// </summary>
public sealed record UpdateCollectionGroupOperationRequest
{
    public required XAmzTargetUpdateCollectionGroup XAmzTarget { get; init; }
}
