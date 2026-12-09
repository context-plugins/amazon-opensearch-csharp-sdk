using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PipelineSummary
{
    /// <summary>
    /// The current status of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCreatingUpdating? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public PipelineStatusReason? StatusReason { get; init; }

    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineName")]
    public string? PipelineName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PipelineArn")]
    public string? PipelineArn { get; init; }

    /// <summary>
    /// The minimum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinUnits")]
    public int? MinUnits { get; init; }

    /// <summary>
    /// The maximum pipeline capacity, in Ingestion Compute Units (ICUs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxUnits")]
    public int? MaxUnits { get; init; }

    /// <summary>
    /// The date and time when the pipeline was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the pipeline was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// A list of destinations to which the pipeline writes data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destinations")]
    public IReadOnlyList<PipelineDestination>? Destinations { get; init; }

    /// <summary>
    /// A list of tags associated with the given pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<OsisTag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipelineSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && PipelineName.ValueEquals(other.PipelineName)
            && PipelineArn.ValueEquals(other.PipelineArn)
            && MinUnits.ValueEquals(other.MinUnits)
            && MaxUnits.ValueEquals(other.MaxUnits)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Destinations.ValueEquals(other.Destinations)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(PipelineName);
        hash.AddValue(PipelineArn);
        hash.AddValue(MinUnits);
        hash.AddValue(MaxUnits);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Destinations);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
