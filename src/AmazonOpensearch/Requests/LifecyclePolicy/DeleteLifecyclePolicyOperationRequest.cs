using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.LifecyclePolicy;

/// <summary>
/// The inputs of the DeleteLifecyclePolicy operation.
/// </summary>
public sealed record DeleteLifecyclePolicyOperationRequest
{
    public required XAmzTargetDeleteLifecyclePolicy XAmzTarget { get; init; }
}
