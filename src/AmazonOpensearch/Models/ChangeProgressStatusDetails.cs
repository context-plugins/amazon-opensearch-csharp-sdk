using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ChangeProgressStatusDetails
{
    /// <summary>
    /// The unique change identifier associated with a specific domain configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeId")]
    public string? ChangeId { get; init; }

    /// <summary>
    /// The time at which the configuration change is made on the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The overall status of the domain configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonOpenSearchServiceEsApi? Status { get; init; }

    /// <summary>
    /// The list of properties in the domain configuration change that are still pending.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingProperties")]
    public IReadOnlyList<string>? PendingProperties { get; init; }

    /// <summary>
    /// The list of properties in the domain configuration change that have completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletedProperties")]
    public IReadOnlyList<string>? CompletedProperties { get; init; }

    /// <summary>
    /// The total number of stages required for the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfStages")]
    public int? TotalNumberOfStages { get; init; }

    /// <summary>
    /// The specific stages that the domain is going through to perform the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeProgressStages")]
    public IReadOnlyList<ChangeProgressStage>? ChangeProgressStages { get; init; }

    /// <summary>
    /// The last time that the status of the configuration change was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    /// <summary>
    /// The current status of the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigChangeStatus")]
    public ConfigChangeStatus? ConfigChangeStatus { get; init; }

    /// <summary>
    /// The IAM principal who initiated the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitiatedBy")]
    public InitiatedBy? InitiatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClonedBlueGreenUpgradeDetails")]
    public ClonedBlueGreenUpgradeDetails? ClonedBlueGreenUpgradeDetails { get; init; }

    /// <summary>
    /// The validation failures that occurred as a result of the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationFailures")]
    public IReadOnlyList<ValidationFailureAmazonOpenSearchServiceEsApi>? ValidationFailures { get; init; }

    /// <summary>
    /// The list of advisory warning codes that were accepted for the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptedWarnings")]
    public IReadOnlyList<string>? AcceptedWarnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChangeProgressStatusDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangeId.ValueEquals(other.ChangeId)
            && StartTime.ValueEquals(other.StartTime)
            && Status.ValueEquals(other.Status)
            && PendingProperties.ValueEquals(other.PendingProperties)
            && CompletedProperties.ValueEquals(other.CompletedProperties)
            && TotalNumberOfStages.ValueEquals(other.TotalNumberOfStages)
            && ChangeProgressStages.ValueEquals(other.ChangeProgressStages)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && ConfigChangeStatus.ValueEquals(other.ConfigChangeStatus)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && ClonedBlueGreenUpgradeDetails.ValueEquals(other.ClonedBlueGreenUpgradeDetails)
            && ValidationFailures.ValueEquals(other.ValidationFailures)
            && AcceptedWarnings.ValueEquals(other.AcceptedWarnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangeId);
        hash.AddValue(StartTime);
        hash.AddValue(Status);
        hash.AddValue(PendingProperties);
        hash.AddValue(CompletedProperties);
        hash.AddValue(TotalNumberOfStages);
        hash.AddValue(ChangeProgressStages);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(ConfigChangeStatus);
        hash.AddValue(InitiatedBy);
        hash.AddValue(ClonedBlueGreenUpgradeDetails);
        hash.AddValue(ValidationFailures);
        hash.AddValue(AcceptedWarnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
