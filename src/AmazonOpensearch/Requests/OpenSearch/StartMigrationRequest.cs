using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the StartMigration operation.
/// </summary>
public sealed record StartMigrationRequest
{
    public OpensearchAppMigrations202111Request? Body { get; init; }
}
