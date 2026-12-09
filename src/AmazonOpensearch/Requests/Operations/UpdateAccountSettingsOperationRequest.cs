using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAccountSettings operation.
/// </summary>
public sealed record UpdateAccountSettingsOperationRequest
{
    public required XAmzTargetUpdateAccountSettings XAmzTarget { get; init; }
}
