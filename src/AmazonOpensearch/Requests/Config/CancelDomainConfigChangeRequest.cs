using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the CancelDomainConfigChange operation.
/// </summary>
public sealed record CancelDomainConfigChangeRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainConfigCancel202111Request? Body { get; init; }
}
