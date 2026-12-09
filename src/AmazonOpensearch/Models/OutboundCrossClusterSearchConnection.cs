using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OutboundCrossClusterSearchConnection
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDomainInfo")]
    public DomainInformation? SourceDomainInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDomainInfo")]
    public DomainInformation? DestinationDomainInfo { get; init; }

    /// <summary>
    /// Specifies the connection id for the outbound cross-cluster search connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossClusterSearchConnectionId")]
    public string? CrossClusterSearchConnectionId { get; init; }

    /// <summary>
    /// Specifies the connection alias for the outbound cross-cluster search connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionAlias")]
    public string? ConnectionAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionStatus")]
    public OutboundCrossClusterSearchConnectionStatus? ConnectionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
