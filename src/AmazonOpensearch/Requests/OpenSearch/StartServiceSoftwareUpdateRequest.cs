using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the StartServiceSoftwareUpdate operation.
/// </summary>
public sealed record StartServiceSoftwareUpdateRequest
{
    public OpensearchServiceSoftwareUpdateStart202111Request? Body { get; init; }
}
