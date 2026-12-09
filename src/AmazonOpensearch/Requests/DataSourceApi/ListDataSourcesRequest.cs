namespace AmazonOpensearch.Requests.DataSourceApi;

/// <summary>
/// The inputs of the ListDataSources operation.
/// </summary>
public sealed record ListDataSourcesRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
