using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateOutboundCrossClusterSearchConnectionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDomainInfo")]
    public DomainInformation? SourceDomainInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDomainInfo")]
    public DomainInformation? DestinationDomainInfo { get; init; }

    /// <summary>
    /// Specifies the connection alias provided during the create connection request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionAlias")]
    public string? ConnectionAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionStatus")]
    public OutboundCrossClusterSearchConnectionStatus? ConnectionStatus { get; init; }

    /// <summary>
    /// Unique id for the created outbound connection, which is used for subsequent operations on connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossClusterSearchConnectionId")]
    public string? CrossClusterSearchConnectionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
