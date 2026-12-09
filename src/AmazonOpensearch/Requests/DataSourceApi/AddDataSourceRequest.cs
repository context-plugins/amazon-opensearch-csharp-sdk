using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.DataSourceApi;

/// <summary>
/// The inputs of the AddDataSource operation.
/// </summary>
public sealed record AddDataSourceRequest
{
    /// <summary>
    /// The name of the domain to add the data source to.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainDataSource202111Request? Body { get; init; }
}
