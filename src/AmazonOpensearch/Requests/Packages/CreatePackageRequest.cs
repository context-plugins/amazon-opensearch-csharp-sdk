using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the CreatePackage operation.
/// </summary>
public sealed record CreatePackageRequest
{
    public Packages202111Request? Body { get; init; }
}
