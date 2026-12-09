namespace AmazonOpensearch.Requests.Osis;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource from which to delete the policy.
    /// </summary>
    public required string ResourceArn { get; init; }
}
