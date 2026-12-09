using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionStream;

/// <summary>
/// The inputs of the GetIngestionStream operation.
/// </summary>
public sealed record GetIngestionStreamOperationRequest
{
    public required XAmzTargetGetIngestionStream XAmzTarget { get; init; }
}
