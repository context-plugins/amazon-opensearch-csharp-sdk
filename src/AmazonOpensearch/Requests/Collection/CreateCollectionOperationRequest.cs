using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Collection;

/// <summary>
/// The inputs of the CreateCollection operation.
/// </summary>
public sealed record CreateCollectionOperationRequest
{
    public required XAmzTargetCreateCollection XAmzTarget { get; init; }
}
