namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the GetUpgradeHistory1 operation.
/// </summary>
public sealed record GetUpgradeHistory1Request
{
    public required string DomainName { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}
