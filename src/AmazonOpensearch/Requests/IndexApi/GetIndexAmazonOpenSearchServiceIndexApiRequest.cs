using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the GetIndexAmazonOpenSearchServiceIndexApi operation.
/// </summary>
public sealed record GetIndexAmazonOpenSearchServiceIndexApiRequest
{
    public required XAmzTargetGetIndex XAmzTarget { get; init; }
}
