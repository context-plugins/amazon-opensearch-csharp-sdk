namespace AmazonOpensearch.Requests.DataSourceApi;

/// <summary>
/// The inputs of the GetDataSource operation.
/// </summary>
public sealed record GetDataSourceRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the data source to get information about.
    /// </summary>
    public required string Name { get; init; }
}
