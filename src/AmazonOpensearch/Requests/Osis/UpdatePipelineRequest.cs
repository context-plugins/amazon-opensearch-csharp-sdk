using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the UpdatePipeline operation.
/// </summary>
public sealed record UpdatePipelineRequest
{
    /// <summary>
    /// The name of the pipeline to update.
    /// </summary>
    public required string PipelineName { get; init; }

    public OsisUpdatePipeline202211Request? Body { get; init; }
}
