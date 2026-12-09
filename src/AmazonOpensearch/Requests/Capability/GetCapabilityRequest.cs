namespace AmazonOpensearch.Requests.Capability;

/// <summary>
/// The inputs of the GetCapability operation.
/// </summary>
public sealed record GetCapabilityRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch UI application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The name of the capability to retrieve information about.
    /// </summary>
    public required string CapabilityName { get; init; }
}
