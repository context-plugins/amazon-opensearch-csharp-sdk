using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityConfig;

/// <summary>
/// The inputs of the CreateSecurityConfig operation.
/// </summary>
public sealed record CreateSecurityConfigOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceSecurityConfigApi XAmzTarget { get; init; }
}
