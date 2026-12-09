using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the CancelServiceSoftwareUpdate operation.
/// </summary>
public sealed record CancelServiceSoftwareUpdateRequest
{
    public OpensearchServiceSoftwareUpdateCancel202111Request? Body { get; init; }
}
