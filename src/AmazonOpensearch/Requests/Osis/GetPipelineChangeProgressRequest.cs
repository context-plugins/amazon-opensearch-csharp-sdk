namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the GetPipelineChangeProgress operation.
/// </summary>
public sealed record GetPipelineChangeProgressRequest
{
    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    public required string PipelineName { get; init; }
}
