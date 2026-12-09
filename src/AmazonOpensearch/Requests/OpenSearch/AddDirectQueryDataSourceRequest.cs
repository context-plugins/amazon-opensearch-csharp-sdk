using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the AddDirectQueryDataSource operation.
/// </summary>
public sealed record AddDirectQueryDataSourceRequest
{
    public OpensearchDirectQueryDataSource202111Request? Body { get; init; }
}
