using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record AcceptInboundConnectionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Connection")]
    public InboundConnection? Connection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
