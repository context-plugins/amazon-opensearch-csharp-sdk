using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.CollectionGroup;

/// <summary>
/// The inputs of the ListCollectionGroups operation.
/// </summary>
public sealed record ListCollectionGroupsOperationRequest
{
    public required XAmzTargetListCollectionGroups XAmzTarget { get; init; }
}
