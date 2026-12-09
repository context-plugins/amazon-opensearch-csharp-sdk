using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.AccessPolicy;

/// <summary>
/// The inputs of the DeleteAccessPolicy operation.
/// </summary>
public sealed record DeleteAccessPolicyOperationRequest
{
    public required XAmzTargetDeleteAccessPolicy XAmzTarget { get; init; }
}
