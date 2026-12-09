using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityPolicy;

/// <summary>
/// The inputs of the ListSecurityPolicies operation.
/// </summary>
public sealed record ListSecurityPoliciesOperationRequest
{
    public required XAmzTargetListSecurityPolicies XAmzTarget { get; init; }
}
