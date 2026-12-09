using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record EbsOptionsAmazonOpenSearchServiceEsApi
{
    /// <summary>
    /// Indicates whether EBS volumes are attached to data nodes in an OpenSearch Service domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSEnabled")]
    public bool? EbsEnabled { get; init; }

    /// <summary>
    /// Specifies the type of EBS volumes attached to data nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeType")]
    public VolumeTypeEbsOptions? VolumeType { get; init; }

    /// <summary>
    /// Specifies the size (in GiB) of EBS volumes attached to data nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSize")]
    public int? VolumeSize { get; init; }

    /// <summary>
    /// Specifies the baseline input/output (I/O) performance of EBS volumes attached to data nodes. Applicable only for the gp3 and provisioned IOPS EBS volume types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Specifies the throughput (in MiB/s) of the EBS volumes attached to data nodes. Applicable only for the gp3 volume type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Throughput")]
    public int? Throughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
