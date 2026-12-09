using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the CancelDomainConfigChange1 operation.
/// </summary>
public sealed record CancelDomainConfigChange1Request
{
    /// <summary>
    /// Name of the OpenSearch Service domain configuration request to cancel.
    /// </summary>
    public required string DomainName { get; init; }

    public EsDomainConfigCancel201511Request? Body { get; init; }
}
