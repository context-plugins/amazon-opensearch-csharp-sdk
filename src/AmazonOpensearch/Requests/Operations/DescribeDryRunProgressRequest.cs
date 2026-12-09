namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDryRunProgress operation.
/// </summary>
public sealed record DescribeDryRunProgressRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the dry run.
    /// </summary>
    public string? DryRunId { get; init; }

    /// <summary>
    /// Whether to include the configuration of the dry run in the response. The configuration specifies the updates that you're planning to make on the domain.
    /// </summary>
    public bool? LoadDryRunConfig { get; init; }
}
