using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the CreateIndex operation.
/// </summary>
public sealed record CreateIndexOperationRequest
{
    public required string DomainName { get; init; }

    public OpensearchDomainIndex202111Request? Body { get; init; }
}
