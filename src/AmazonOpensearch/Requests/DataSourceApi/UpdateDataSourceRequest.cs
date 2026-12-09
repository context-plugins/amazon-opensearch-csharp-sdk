using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.DataSourceApi;

/// <summary>
/// The inputs of the UpdateDataSource operation.
/// </summary>
public sealed record UpdateDataSourceRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The name of the data source to modify.
    /// </summary>
    public required string Name { get; init; }

    public OpensearchDomainDataSource202111RequestUpdateDataSource? Body { get; init; }
}
