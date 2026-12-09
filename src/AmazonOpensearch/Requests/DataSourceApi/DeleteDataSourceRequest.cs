namespace AmazonOpensearch.Requests.DataSourceApi;

/// <summary>
/// The inputs of the DeleteDataSource operation.
/// </summary>
public sealed record DeleteDataSourceRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the data source to delete.
    /// </summary>
    public required string Name { get; init; }
}
