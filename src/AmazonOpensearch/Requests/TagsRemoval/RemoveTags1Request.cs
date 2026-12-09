using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.TagsRemoval;

/// <summary>
/// The inputs of the RemoveTags1 operation.
/// </summary>
public sealed record RemoveTags1Request
{
    public TagsRemoval201511Request? Body { get; init; }
}
