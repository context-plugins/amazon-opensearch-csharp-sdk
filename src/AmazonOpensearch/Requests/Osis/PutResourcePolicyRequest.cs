using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource to attach the policy to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public OsisResourcePolicy202211Request? Body { get; init; }
}
