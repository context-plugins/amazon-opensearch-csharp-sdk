using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PipelineEndpoint
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline associated with this endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineArn")]
    public string? PipelineArn { get; init; }

    /// <summary>
    /// The unique identifier for the pipeline endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The current status of the pipeline endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCreatingAmazonOpenSearchServiceOsisApi? Status { get; init; }

    /// <summary>
    /// The ID of the VPC where the pipeline endpoint is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcOptions")]
    public PipelineEndpointVpcOptions? VpcOptions { get; init; }

    /// <summary>
    /// The URL used to ingest data to the pipeline through the VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestEndpointUrl")]
    public string? IngestEndpointUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
