using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.TagsRemoval;

/// <summary>
/// The inputs of the RemoveTags operation.
/// </summary>
public sealed record RemoveTagsRequest
{
    public TagsRemoval202111Request? Body { get; init; }
}
