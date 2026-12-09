using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.AccessPolicy;

/// <summary>
/// The inputs of the CreateAccessPolicy operation.
/// </summary>
public sealed record CreateAccessPolicyOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
