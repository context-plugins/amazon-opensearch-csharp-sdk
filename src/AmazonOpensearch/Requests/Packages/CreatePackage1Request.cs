using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the CreatePackage1 operation.
/// </summary>
public sealed record CreatePackage1Request
{
    public Packages201511Request? Body { get; init; }
}
