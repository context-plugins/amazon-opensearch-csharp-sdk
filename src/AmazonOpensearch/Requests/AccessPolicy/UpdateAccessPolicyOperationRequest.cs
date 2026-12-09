using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.AccessPolicy;

/// <summary>
/// The inputs of the UpdateAccessPolicy operation.
/// </summary>
public sealed record UpdateAccessPolicyOperationRequest
{
    public required XAmzTargetUpdateAccessPolicy XAmzTarget { get; init; }
}
