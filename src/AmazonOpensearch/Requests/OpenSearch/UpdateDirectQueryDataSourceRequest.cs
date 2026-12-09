using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the UpdateDirectQueryDataSource operation.
/// </summary>
public sealed record UpdateDirectQueryDataSourceRequest
{
    /// <summary>
    /// A unique, user-defined label to identify the data source within your OpenSearch Service environment.
    /// </summary>
    public required string DataSourceName { get; init; }

    public OpensearchDirectQueryDataSource202111RequestUpdateDirectQueryDataSource? Body { get; init; }
}
