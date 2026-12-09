using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.CollectionGroup;

/// <summary>
/// The inputs of the CreateCollectionGroup operation.
/// </summary>
public sealed record CreateCollectionGroupOperationRequest
{
    public required XAmzTargetCreateCollectionGroup XAmzTarget { get; init; }
}
