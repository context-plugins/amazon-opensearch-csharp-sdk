using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.LifecyclePolicy;

/// <summary>
/// The inputs of the UpdateLifecyclePolicy operation.
/// </summary>
public sealed record UpdateLifecyclePolicyOperationRequest
{
    public required XAmzTargetUpdateLifecyclePolicy XAmzTarget { get; init; }
}
