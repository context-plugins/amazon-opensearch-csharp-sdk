using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.IndexApi;

/// <summary>
/// The inputs of the CreateIndexAmazonOpenSearchServiceIndexApi operation.
/// </summary>
public sealed record CreateIndexAmazonOpenSearchServiceIndexApiRequest
{
    public required XAmzTargetAmazonOpenSearchServiceIndexApi XAmzTarget { get; init; }
}
