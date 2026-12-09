namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the GetMigration operation.
/// </summary>
public sealed record GetMigrationRequest
{
    /// <summary>
    /// The unique identifier of the migration job to retrieve.
    /// </summary>
    public required string MigrationId { get; init; }
}
