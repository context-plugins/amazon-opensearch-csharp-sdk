using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EsEbsOptions
{
    /// <summary>
    /// Specifies whether EBS-based storage is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSEnabled")]
    public bool? EbsEnabled { get; init; }

    /// <summary>
    /// Specifies the volume type for EBS-based storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeType")]
    public VolumeTypeEsEbsOptions? VolumeType { get; init; }

    /// <summary>
    /// Integer to specify the size of an EBS volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSize")]
    public int? VolumeSize { get; init; }

    /// <summary>
    /// Specifies the IOPS for Provisioned IOPS And GP3 EBS volume (SSD).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Specifies the Throughput for GP3 EBS volume (SSD).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Throughput")]
    public int? Throughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
