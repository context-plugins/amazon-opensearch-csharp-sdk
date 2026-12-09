using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityConfig;

/// <summary>
/// The inputs of the ListSecurityConfigs operation.
/// </summary>
public sealed record ListSecurityConfigsOperationRequest
{
    public required XAmzTargetListSecurityConfigs XAmzTarget { get; init; }
}
