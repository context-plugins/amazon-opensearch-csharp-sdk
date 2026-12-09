using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the UpdateIndexAmazonOpenSearchServiceIndexApi operation.
/// </summary>
public sealed record UpdateIndexAmazonOpenSearchServiceIndexApiRequest
{
    public required XAmzTargetUpdateIndex XAmzTarget { get; init; }
}
