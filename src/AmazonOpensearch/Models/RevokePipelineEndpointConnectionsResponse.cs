using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record RevokePipelineEndpointConnectionsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline from which endpoint connections were revoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineArn")]
    public string? PipelineArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
