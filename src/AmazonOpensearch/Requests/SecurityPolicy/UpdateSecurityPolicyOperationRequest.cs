using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityPolicy;

/// <summary>
/// The inputs of the UpdateSecurityPolicy operation.
/// </summary>
public sealed record UpdateSecurityPolicyOperationRequest
{
    public required XAmzTargetUpdateSecurityPolicy XAmzTarget { get; init; }
}
