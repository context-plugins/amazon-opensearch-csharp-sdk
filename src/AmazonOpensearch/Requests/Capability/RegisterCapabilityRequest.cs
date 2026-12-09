using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Capability;

/// <summary>
/// The inputs of the RegisterCapability operation.
/// </summary>
public sealed record RegisterCapabilityRequest
{
    /// <summary>
    /// The unique identifier of the OpenSearch UI application to register the capability for.
    /// </summary>
    public required string ApplicationId { get; init; }

    public OpensearchApplicationCapabilityRegister202111Request? Body { get; init; }
}
