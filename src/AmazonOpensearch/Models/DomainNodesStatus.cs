using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DomainNodesStatus
{
    /// <summary>
    /// The ID of the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeId")]
    public string? NodeId { get; init; }

    /// <summary>
    /// Indicates whether the nodes is a data, master, or UltraWarm node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeType")]
    public NodeTypeDomainNodesStatus? NodeType { get; init; }

    /// <summary>
    /// The Availability Zone of the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The instance type information of the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeDomainNodesStatus? InstanceType { get; init; }

    /// <summary>
    /// Indicates if the node is active or in standby.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeStatus")]
    public NodeStatus? NodeStatus { get; init; }

    /// <summary>
    /// Indicates if the node has EBS or instance storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// If the nodes has EBS storage, indicates if the volume type is gp2 or gp3. Only applicable for data nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageVolumeType")]
    public StorageVolumeType? StorageVolumeType { get; init; }

    /// <summary>
    /// The storage size of the node, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageSize")]
    public string? StorageSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
