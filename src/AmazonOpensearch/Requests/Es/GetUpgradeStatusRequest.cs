namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the GetUpgradeStatus operation.
/// </summary>
public sealed record GetUpgradeStatusRequest
{
    /// <summary>
    /// The domain of the domain to get upgrade status information for.
    /// </summary>
    public required string DomainName { get; init; }
}
