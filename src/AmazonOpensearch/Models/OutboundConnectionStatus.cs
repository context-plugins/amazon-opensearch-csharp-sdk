using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OutboundConnectionStatus
{
    /// <summary>
    /// The status code for the outbound connection. Can be one of the following: VALIDATING - The outbound connection request is being validated. VALIDATION_FAILED - Validation failed for the connection request. PENDING_ACCEPTANCE: Outbound connection request is validated and is not yet accepted by the remote domain owner. APPROVED - Outbound connection has been approved by the remote domain owner for getting provisioned. PROVISIONING - Outbound connection request is in process. ACTIVE - Outbound connection is active and ready to use. REJECTING - Outbound connection rejection by remote domain owner i
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCode")]
    public StatusCodeAmazonOpenSearchServiceOpenSearchApi? StatusCode { get; init; }

    /// <summary>
    /// Verbose information for the outbound connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
