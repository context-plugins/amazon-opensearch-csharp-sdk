using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the RevokePipelineEndpointConnections operation.
/// </summary>
public sealed record RevokePipelineEndpointConnectionsRequest
{
    public OsisRevokePipelineEndpointConnections202211Request? Body { get; init; }
}
