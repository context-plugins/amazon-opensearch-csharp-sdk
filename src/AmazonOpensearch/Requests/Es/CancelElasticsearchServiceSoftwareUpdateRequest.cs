using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the CancelElasticsearchServiceSoftwareUpdate operation.
/// </summary>
public sealed record CancelElasticsearchServiceSoftwareUpdateRequest
{
    public EsServiceSoftwareUpdateCancel201511Request? Body { get; init; }
}
