namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the GetPipeline operation.
/// </summary>
public sealed record GetPipelineRequest
{
    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    public required string PipelineName { get; init; }
}
