using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.CollectionGroup;

/// <summary>
/// The inputs of the DeleteCollectionGroup operation.
/// </summary>
public sealed record DeleteCollectionGroupOperationRequest
{
    public required XAmzTargetDeleteCollectionGroup XAmzTarget { get; init; }
}
