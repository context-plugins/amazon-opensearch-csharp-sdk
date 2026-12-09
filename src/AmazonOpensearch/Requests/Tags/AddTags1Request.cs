using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Tags;

/// <summary>
/// The inputs of the AddTags1 operation.
/// </summary>
public sealed record AddTags1Request
{
    public Tags201511Request? Body { get; init; }
}
