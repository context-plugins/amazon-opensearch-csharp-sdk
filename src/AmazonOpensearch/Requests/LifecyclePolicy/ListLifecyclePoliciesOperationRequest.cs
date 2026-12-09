using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.LifecyclePolicy;

/// <summary>
/// The inputs of the ListLifecyclePolicies operation.
/// </summary>
public sealed record ListLifecyclePoliciesOperationRequest
{
    public required XAmzTargetListLifecyclePolicies XAmzTarget { get; init; }
}
