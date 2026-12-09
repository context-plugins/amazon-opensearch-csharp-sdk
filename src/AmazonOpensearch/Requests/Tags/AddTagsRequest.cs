using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Tags;

/// <summary>
/// The inputs of the AddTags operation.
/// </summary>
public sealed record AddTagsRequest
{
    public Tags202111Request? Body { get; init; }
}
