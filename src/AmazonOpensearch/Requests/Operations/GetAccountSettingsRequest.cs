using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the GetAccountSettings operation.
/// </summary>
public sealed record GetAccountSettingsRequest
{
    public required XAmzTargetGetAccountSettings XAmzTarget { get; init; }
}
