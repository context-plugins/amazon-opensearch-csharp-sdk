namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the GetResourcePolicy operation.
/// </summary>
public sealed record GetResourcePolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource for which to retrieve the policy.
    /// </summary>
    public required string ResourceArn { get; init; }
}
