namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the GetDirectQueryDataSource operation.
/// </summary>
public sealed record GetDirectQueryDataSourceRequest
{
    /// <summary>
    /// A unique, user-defined label that identifies the data source within your OpenSearch Service environment.
    /// </summary>
    public required string DataSourceName { get; init; }
}
