namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the GetDomainMaintenanceStatus operation.
/// </summary>
public sealed record GetDomainMaintenanceStatusRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The request ID of the maintenance action.
    /// </summary>
    public required string MaintenanceId { get; init; }
}
