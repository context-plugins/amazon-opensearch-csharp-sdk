using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetEffectiveLifecyclePolicy operation.
/// </summary>
public sealed record BatchGetEffectiveLifecyclePolicyOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceOperationsApi XAmzTarget { get; init; }
}
