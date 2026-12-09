namespace AmazonOpensearch.Requests.Capability;

/// <summary>
/// The inputs of the DeregisterCapability operation.
/// </summary>
public sealed record DeregisterCapabilityRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch UI application to deregister the capability from.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The name of the capability to deregister.
    /// </summary>
    public required string CapabilityName { get; init; }
}
