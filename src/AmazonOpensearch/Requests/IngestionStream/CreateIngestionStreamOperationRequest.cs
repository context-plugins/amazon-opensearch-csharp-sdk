using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionStream;

/// <summary>
/// The inputs of the CreateIngestionStream operation.
/// </summary>
public sealed record CreateIngestionStreamOperationRequest
{
    public required XAmzTargetAmazonOpenSearchServiceIngestionStreamApi XAmzTarget { get; init; }
}
