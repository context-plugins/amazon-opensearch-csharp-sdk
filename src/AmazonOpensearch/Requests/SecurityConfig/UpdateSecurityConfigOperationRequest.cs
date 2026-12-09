using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityConfig;

/// <summary>
/// The inputs of the UpdateSecurityConfig operation.
/// </summary>
public sealed record UpdateSecurityConfigOperationRequest
{
    public required XAmzTargetUpdateSecurityConfig XAmzTarget { get; init; }
}
