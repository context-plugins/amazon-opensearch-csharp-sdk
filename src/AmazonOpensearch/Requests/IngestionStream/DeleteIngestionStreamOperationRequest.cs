using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionStream;

/// <summary>
/// The inputs of the DeleteIngestionStream operation.
/// </summary>
public sealed record DeleteIngestionStreamOperationRequest
{
    public required XAmzTargetDeleteIngestionStream XAmzTarget { get; init; }
}
