using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityConfig;

/// <summary>
/// The inputs of the GetSecurityConfig operation.
/// </summary>
public sealed record GetSecurityConfigOperationRequest
{
    public required XAmzTargetGetSecurityConfig XAmzTarget { get; init; }
}
