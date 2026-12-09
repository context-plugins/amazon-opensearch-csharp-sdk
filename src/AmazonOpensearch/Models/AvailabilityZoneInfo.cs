using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record AvailabilityZoneInfo
{
    /// <summary>
    /// The name of the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneName")]
    public string? AvailabilityZoneName { get; init; }

    /// <summary>
    /// The current state of the Availability Zone. Current options are Active and StandBy. Active - Data nodes in the Availability Zone are in use. StandBy - Data nodes in the Availability Zone are in a standby state. NotAvailable - Unable to retrieve information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneStatus")]
    public ZoneStatus? ZoneStatus { get; init; }

    /// <summary>
    /// The total number of data nodes configured in the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfiguredDataNodeCount")]
    public string? ConfiguredDataNodeCount { get; init; }

    /// <summary>
    /// The number of data nodes active in the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableDataNodeCount")]
    public string? AvailableDataNodeCount { get; init; }

    /// <summary>
    /// The total number of primary and replica shards in the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalShards")]
    public string? TotalShards { get; init; }

    /// <summary>
    /// The total number of primary and replica shards that aren't allocated to any of the nodes in the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUnAssignedShards")]
    public string? TotalUnAssignedShards { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
