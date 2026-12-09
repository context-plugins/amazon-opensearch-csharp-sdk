namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the DeletePipelineEndpoint operation.
/// </summary>
public sealed record DeletePipelineEndpointRequest
{
    /// <summary>
    /// The unique identifier of the pipeline endpoint to delete.
    /// </summary>
    public required string EndpointId { get; init; }
}
