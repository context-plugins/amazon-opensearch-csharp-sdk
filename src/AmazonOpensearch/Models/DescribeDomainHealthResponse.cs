using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record DescribeDomainHealthResponse
{
    /// <summary>
    /// The current state of the domain. Processing - The domain has updates in progress. Active - Requested changes have been processed and deployed to the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainState")]
    public DomainState? DomainState { get; init; }

    /// <summary>
    /// The number of Availability Zones configured for the domain. If the service is unable to fetch this information, it will return NotAvailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneCount")]
    public string? AvailabilityZoneCount { get; init; }

    /// <summary>
    /// The number of active Availability Zones configured for the domain. If the service is unable to fetch this information, it will return NotAvailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveAvailabilityZoneCount")]
    public string? ActiveAvailabilityZoneCount { get; init; }

    /// <summary>
    /// The number of standby Availability Zones configured for the domain. If the service is unable to fetch this information, it will return NotAvailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandByAvailabilityZoneCount")]
    public string? StandByAvailabilityZoneCount { get; init; }

    /// <summary>
    /// The number of data nodes configured for the domain. If the service is unable to fetch this information, it will return NotAvailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataNodeCount")]
    public string? DataNodeCount { get; init; }

    /// <summary>
    /// A boolean that indicates if dedicated master nodes are activated for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedMaster")]
    public bool? DedicatedMaster { get; init; }

    /// <summary>
    /// The number of nodes that can be elected as a master node. If dedicated master nodes is turned on, this value is the number of dedicated master nodes configured for the domain. If the service is unable to fetch this information, it will return NotAvailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterEligibleNodeCount")]
    public string? MasterEligibleNodeCount { get; init; }

    /// <summary>
    /// The number of warm nodes configured for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmNodeCount")]
    public string? WarmNodeCount { get; init; }

    /// <summary>
    /// Indicates whether the domain has an elected master node. Available - The domain has an elected master node. UnAvailable - The master node hasn't yet been elected, and a quorum to elect a new master node hasn't been reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterNode")]
    public MasterNode? MasterNode { get; init; }

    /// <summary>
    /// The current health status of your cluster. Red - At least one primary shard is not allocated to any node. Yellow - All primary shards are allocated to nodes, but some replicas aren’t. Green - All primary shards and their replicas are allocated to nodes. NotAvailable - Unable to retrieve cluster health.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterHealth")]
    public ClusterHealth? ClusterHealth { get; init; }

    /// <summary>
    /// The total number of primary and replica shards for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalShards")]
    public string? TotalShards { get; init; }

    /// <summary>
    /// The total number of primary and replica shards not allocated to any of the nodes for the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUnAssignedShards")]
    public string? TotalUnAssignedShards { get; init; }

    /// <summary>
    /// A list of EnvironmentInfo for the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentInformation")]
    public IReadOnlyList<EnvironmentInfo>? EnvironmentInformation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDomainHealthResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainState.ValueEquals(other.DomainState)
            && AvailabilityZoneCount.ValueEquals(other.AvailabilityZoneCount)
            && ActiveAvailabilityZoneCount.ValueEquals(other.ActiveAvailabilityZoneCount)
            && StandByAvailabilityZoneCount.ValueEquals(other.StandByAvailabilityZoneCount)
            && DataNodeCount.ValueEquals(other.DataNodeCount)
            && DedicatedMaster.ValueEquals(other.DedicatedMaster)
            && MasterEligibleNodeCount.ValueEquals(other.MasterEligibleNodeCount)
            && WarmNodeCount.ValueEquals(other.WarmNodeCount)
            && MasterNode.ValueEquals(other.MasterNode)
            && ClusterHealth.ValueEquals(other.ClusterHealth)
            && TotalShards.ValueEquals(other.TotalShards)
            && TotalUnAssignedShards.ValueEquals(other.TotalUnAssignedShards)
            && EnvironmentInformation.ValueEquals(other.EnvironmentInformation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainState);
        hash.AddValue(AvailabilityZoneCount);
        hash.AddValue(ActiveAvailabilityZoneCount);
        hash.AddValue(StandByAvailabilityZoneCount);
        hash.AddValue(DataNodeCount);
        hash.AddValue(DedicatedMaster);
        hash.AddValue(MasterEligibleNodeCount);
        hash.AddValue(WarmNodeCount);
        hash.AddValue(MasterNode);
        hash.AddValue(ClusterHealth);
        hash.AddValue(TotalShards);
        hash.AddValue(TotalUnAssignedShards);
        hash.AddValue(EnvironmentInformation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
