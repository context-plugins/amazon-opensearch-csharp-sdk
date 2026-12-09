using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the CreatePipelineEndpoint operation.
/// </summary>
public sealed record CreatePipelineEndpointRequest
{
    public OsisCreatePipelineEndpoint202211Request? Body { get; init; }
}
