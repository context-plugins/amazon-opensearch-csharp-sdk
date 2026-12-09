using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityPolicy;

/// <summary>
/// The inputs of the DeleteSecurityPolicy operation.
/// </summary>
public sealed record DeleteSecurityPolicyOperationRequest
{
    public required XAmzTargetDeleteSecurityPolicy XAmzTarget { get; init; }
}
