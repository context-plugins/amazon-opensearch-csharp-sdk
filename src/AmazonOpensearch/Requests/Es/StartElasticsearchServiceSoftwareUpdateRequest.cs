using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the StartElasticsearchServiceSoftwareUpdate operation.
/// </summary>
public sealed record StartElasticsearchServiceSoftwareUpdateRequest
{
    public EsServiceSoftwareUpdateStart201511Request? Body { get; init; }
}
