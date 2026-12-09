using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetVpcEndpoint operation.
/// </summary>
public sealed record BatchGetVpcEndpointOperationRequest
{
    public required XAmzTargetBatchGetVpcEndpoint XAmzTarget { get; init; }
}
