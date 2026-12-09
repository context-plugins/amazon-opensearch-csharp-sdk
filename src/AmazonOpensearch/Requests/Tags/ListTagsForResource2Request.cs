using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource2 operation.
/// </summary>
public sealed record ListTagsForResource2Request
{
    public required XAmzTargetAmazonOpenSearchServiceTagsApi XAmzTarget { get; init; }
}
