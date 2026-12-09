using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityPolicy;

/// <summary>
/// The inputs of the CreateSecurityPolicy operation.
/// </summary>
public sealed record CreateSecurityPolicyOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi XAmzTarget { get; init; }
}
