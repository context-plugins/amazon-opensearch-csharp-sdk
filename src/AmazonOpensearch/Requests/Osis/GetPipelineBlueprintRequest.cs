namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the GetPipelineBlueprint operation.
/// </summary>
public sealed record GetPipelineBlueprintRequest
{
    /// <summary>
    /// The name of the blueprint to retrieve.
    /// </summary>
    public required string BlueprintName { get; init; }

    /// <summary>
    /// The format format of the blueprint to retrieve.
    /// </summary>
    public string? Format { get; init; }
}
