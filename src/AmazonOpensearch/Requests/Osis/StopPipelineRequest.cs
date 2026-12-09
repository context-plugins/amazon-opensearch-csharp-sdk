namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the StopPipeline operation.
/// </summary>
public sealed record StopPipelineRequest
{
    /// <summary>
    /// The name of the pipeline to stop.
    /// </summary>
    public required string PipelineName { get; init; }
}
