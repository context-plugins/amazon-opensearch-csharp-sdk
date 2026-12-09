using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.AccessPolicy;

/// <summary>
/// The inputs of the ListAccessPolicies operation.
/// </summary>
public sealed record ListAccessPoliciesOperationRequest
{
    public required XAmzTargetListAccessPolicies XAmzTarget { get; init; }
}
