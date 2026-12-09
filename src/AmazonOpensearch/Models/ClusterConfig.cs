using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ClusterConfig
{
    /// <summary>
    /// Instance type of data nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceType? InstanceType { get; init; }

    /// <summary>
    /// Number of data nodes in the cluster. This number must be greater than 1, otherwise you receive a validation exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// Indicates whether dedicated master nodes are enabled for the cluster.True if the cluster will use a dedicated master node.False if the cluster will not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterEnabled")]
    public bool? DedicatedMasterEnabled { get; init; }

    /// <summary>
    /// Indicates whether multiple Availability Zones are enabled. For more information, see Configuring a multi-AZ domain in Amazon OpenSearch Service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneAwarenessEnabled")]
    public bool? ZoneAwarenessEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneAwarenessConfig")]
    public ZoneAwarenessConfig? ZoneAwarenessConfig { get; init; }

    /// <summary>
    /// OpenSearch Service instance type of the dedicated master nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterType")]
    public DedicatedMasterType? DedicatedMasterType { get; init; }

    /// <summary>
    /// Number of dedicated master nodes in the cluster. This number must be greater than 2 and not 4, otherwise you receive a validation exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMasterCount")]
    public int? DedicatedMasterCount { get; init; }

    /// <summary>
    /// Whether to enable warm storage for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmEnabled")]
    public bool? WarmEnabled { get; init; }

    /// <summary>
    /// The instance type for the cluster's warm nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmType")]
    public WarmType? WarmType { get; init; }

    /// <summary>
    /// The number of warm nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmCount")]
    public int? WarmCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColdStorageOptions")]
    public ColdStorageOptions? ColdStorageOptions { get; init; }

    /// <summary>
    /// A boolean that indicates whether a multi-AZ domain is turned on with a standby AZ. For more information, see Configuring a multi-AZ domain in Amazon OpenSearch Service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZWithStandbyEnabled")]
    public bool? MultiAzWithStandbyEnabled { get; init; }

    /// <summary>
    /// List of node options for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeOptions")]
    public IReadOnlyList<NodeOption>? NodeOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClusterConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && DedicatedMasterEnabled.ValueEquals(other.DedicatedMasterEnabled)
            && ZoneAwarenessEnabled.ValueEquals(other.ZoneAwarenessEnabled)
            && ZoneAwarenessConfig.ValueEquals(other.ZoneAwarenessConfig)
            && DedicatedMasterType.ValueEquals(other.DedicatedMasterType)
            && DedicatedMasterCount.ValueEquals(other.DedicatedMasterCount)
            && WarmEnabled.ValueEquals(other.WarmEnabled)
            && WarmType.ValueEquals(other.WarmType)
            && WarmCount.ValueEquals(other.WarmCount)
            && ColdStorageOptions.ValueEquals(other.ColdStorageOptions)
            && MultiAzWithStandbyEnabled.ValueEquals(other.MultiAzWithStandbyEnabled)
            && NodeOptions.ValueEquals(other.NodeOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(InstanceCount);
        hash.AddValue(DedicatedMasterEnabled);
        hash.AddValue(ZoneAwarenessEnabled);
        hash.AddValue(ZoneAwarenessConfig);
        hash.AddValue(DedicatedMasterType);
        hash.AddValue(DedicatedMasterCount);
        hash.AddValue(WarmEnabled);
        hash.AddValue(WarmType);
        hash.AddValue(WarmCount);
        hash.AddValue(ColdStorageOptions);
        hash.AddValue(MultiAzWithStandbyEnabled);
        hash.AddValue(NodeOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
