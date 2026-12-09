using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the GetPoliciesStats operation.
/// </summary>
public sealed record GetPoliciesStatsRequest
{
    public required XAmzTargetGetPoliciesStats XAmzTarget { get; init; }
}
