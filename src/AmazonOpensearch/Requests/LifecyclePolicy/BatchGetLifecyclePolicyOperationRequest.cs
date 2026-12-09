using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.LifecyclePolicy;

/// <summary>
/// The inputs of the BatchGetLifecyclePolicy operation.
/// </summary>
public sealed record BatchGetLifecyclePolicyOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi XAmzTarget { get; init; }
}
