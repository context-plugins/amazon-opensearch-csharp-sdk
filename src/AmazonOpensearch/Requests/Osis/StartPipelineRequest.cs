namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the StartPipeline operation.
/// </summary>
public sealed record StartPipelineRequest
{
    /// <summary>
    /// The name of the pipeline to start.
    /// </summary>
    public required string PipelineName { get; init; }
}
