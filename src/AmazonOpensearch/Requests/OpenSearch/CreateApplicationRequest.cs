using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationRequest
{
    public OpensearchApplication202111Request? Body { get; init; }
}
