using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.LifecyclePolicy;

/// <summary>
/// The inputs of the CreateLifecyclePolicy operation.
/// </summary>
public sealed record CreateLifecyclePolicyOperationRequest
{
    public required XAmzTargetCreateLifecyclePolicy XAmzTarget { get; init; }
}
