namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the GetUpgradeStatus1 operation.
/// </summary>
public sealed record GetUpgradeStatus1Request
{
    public required string DomainName { get; init; }
}
