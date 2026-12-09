using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record VpcAttachmentOptions
{
    /// <summary>
    /// Whether a VPC is attached to the pipeline.
    /// </summary>
    [JsonPropertyName("AttachToVpc")]
    public required bool AttachToVpc { get; init; }

    /// <summary>
    /// The CIDR block to be reserved for OpenSearch Ingestion to create elastic network interfaces (ENIs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
