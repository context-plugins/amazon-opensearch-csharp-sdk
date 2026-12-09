namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the ListMigrations operation.
/// </summary>
public sealed record ListMigrationsRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch application to list migrations for.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// Filters the results by migration status. Valid values are PENDING, IN_PROGRESS, SUCCEEDED, and FAILED.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
