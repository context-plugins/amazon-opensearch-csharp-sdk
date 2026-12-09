namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteDirectQueryDataSource operation.
/// </summary>
public sealed record DeleteDirectQueryDataSourceRequest
{
    /// <summary>
    /// A unique, user-defined label to identify the data source within your OpenSearch Service environment.
    /// </summary>
    public required string DataSourceName { get; init; }
}
