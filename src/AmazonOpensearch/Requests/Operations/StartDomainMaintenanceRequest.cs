using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the StartDomainMaintenance operation.
/// </summary>
public sealed record StartDomainMaintenanceRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainDomainMaintenance202111Request? Body { get; init; }
}
