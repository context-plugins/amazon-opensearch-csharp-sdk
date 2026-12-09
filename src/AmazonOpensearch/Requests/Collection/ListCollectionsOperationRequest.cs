using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Collection;

/// <summary>
/// The inputs of the ListCollections operation.
/// </summary>
public sealed record ListCollectionsOperationRequest
{
    public required XAmzTargetListCollections XAmzTarget { get; init; }
}
