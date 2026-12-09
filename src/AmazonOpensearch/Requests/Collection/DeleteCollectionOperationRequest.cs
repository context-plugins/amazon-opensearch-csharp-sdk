using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Collection;

/// <summary>
/// The inputs of the DeleteCollection operation.
/// </summary>
public sealed record DeleteCollectionOperationRequest
{
    public required XAmzTargetDeleteCollection XAmzTarget { get; init; }
}
