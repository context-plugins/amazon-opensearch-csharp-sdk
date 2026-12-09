using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the DeleteIndexAmazonOpenSearchServiceIndexApi operation.
/// </summary>
public sealed record DeleteIndexAmazonOpenSearchServiceIndexApiRequest
{
    public required XAmzTargetDeleteIndex XAmzTarget { get; init; }
}
