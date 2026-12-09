using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PipelineEndpointConnection
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline in the endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineArn")]
    public string? PipelineArn { get; init; }

    /// <summary>
    /// The unique identifier of the endpoint in the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The current status of the pipeline endpoint connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusPipelineEndpointConnection? Status { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the VPC endpoint used in this connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointOwner")]
    public string? VpcEndpointOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
