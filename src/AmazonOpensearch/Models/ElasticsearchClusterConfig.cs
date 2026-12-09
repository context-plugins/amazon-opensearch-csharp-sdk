using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ElasticsearchClusterConfig
{
    /// <summary>
    /// The instance type for an Elasticsearch cluster. UltraWarm instance types are not supported for data instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeElasticsearchClusterConfig? InstanceType { get; init; }

    /// <summary>
    /// The number of instances in the specified domain cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// A boolean value to indicate whether a dedicated master node is enabled. See About Dedicated Master Nodes for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterEnabled")]
    public bool? DedicatedMasterEnabled { get; init; }

    /// <summary>
    /// A boolean value to indicate whether zone awareness is enabled. See About Zone Awareness for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneAwarenessEnabled")]
    public bool? ZoneAwarenessEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneAwarenessConfig")]
    public EsZoneAwarenessConfig? ZoneAwarenessConfig { get; init; }

    /// <summary>
    /// The instance type for a dedicated master node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterType")]
    public DedicatedMasterTypeElasticsearchClusterConfig? DedicatedMasterType { get; init; }

    /// <summary>
    /// Total number of dedicated master nodes, active and on standby, for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterCount")]
    public int? DedicatedMasterCount { get; init; }

    /// <summary>
    /// True to enable warm storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmEnabled")]
    public bool? WarmEnabled { get; init; }

    /// <summary>
    /// The instance type for the Elasticsearch cluster's warm nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmType")]
    public WarmTypeElasticsearchClusterConfig? WarmType { get; init; }

    /// <summary>
    /// The number of warm nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmCount")]
    public int? WarmCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColdStorageOptions")]
    public EsColdStorageOptions? ColdStorageOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
