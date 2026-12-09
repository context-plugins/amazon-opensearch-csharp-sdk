using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.CollectionGroup;

/// <summary>
/// The inputs of the BatchGetCollectionGroup operation.
/// </summary>
public sealed record BatchGetCollectionGroupOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceCollectionGroupApi XAmzTarget { get; init; }
}
