using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ChangeProgressStatus
{
    /// <summary>
    /// The time at which the configuration change is made on the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The overall status of the pipeline configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonOpenSearchServiceOsisApi? Status { get; init; }

    /// <summary>
    /// The total number of stages required for the pipeline configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfStages")]
    public int? TotalNumberOfStages { get; init; }

    /// <summary>
    /// Information about the stages that the pipeline is going through to perform the configuration change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeProgressStages")]
    public IReadOnlyList<OsisChangeProgressStage>? ChangeProgressStages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChangeProgressStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartTime.ValueEquals(other.StartTime)
            && Status.ValueEquals(other.Status)
            && TotalNumberOfStages.ValueEquals(other.TotalNumberOfStages)
            && ChangeProgressStages.ValueEquals(other.ChangeProgressStages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartTime);
        hash.AddValue(Status);
        hash.AddValue(TotalNumberOfStages);
        hash.AddValue(ChangeProgressStages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
