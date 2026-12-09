using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.SecurityConfig;

/// <summary>
/// The inputs of the DeleteSecurityConfig operation.
/// </summary>
public sealed record DeleteSecurityConfigOperationRequest
{
    public required XAmzTargetDeleteSecurityConfig XAmzTarget { get; init; }
}
