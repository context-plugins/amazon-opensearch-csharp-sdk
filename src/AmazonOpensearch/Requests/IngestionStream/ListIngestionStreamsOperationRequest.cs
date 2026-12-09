using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IngestionStream;

/// <summary>
/// The inputs of the ListIngestionStreams operation.
/// </summary>
public sealed record ListIngestionStreamsOperationRequest
{
    public required XAmzTargetListIngestionStreams XAmzTarget { get; init; }
}
