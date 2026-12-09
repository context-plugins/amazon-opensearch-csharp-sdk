using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the ValidatePipeline operation.
/// </summary>
public sealed record ValidatePipelineRequest
{
    public OsisValidatePipeline202211Request? Body { get; init; }
}
