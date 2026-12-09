using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Collection;

/// <summary>
/// The inputs of the BatchGetCollection operation.
/// </summary>
public sealed record BatchGetCollectionOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceCollectionApi XAmzTarget { get; init; }
}
