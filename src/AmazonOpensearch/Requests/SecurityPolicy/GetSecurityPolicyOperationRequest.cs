using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityPolicy;

/// <summary>
/// The inputs of the GetSecurityPolicy operation.
/// </summary>
public sealed record GetSecurityPolicyOperationRequest
{
    public required XAmzTargetGetSecurityPolicy XAmzTarget { get; init; }
}
