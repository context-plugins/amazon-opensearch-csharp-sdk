using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.AccessPolicy;

/// <summary>
/// The inputs of the GetAccessPolicy operation.
/// </summary>
public sealed record GetAccessPolicyOperationRequest
{
    public required XAmzTargetGetAccessPolicy XAmzTarget { get; init; }
}
