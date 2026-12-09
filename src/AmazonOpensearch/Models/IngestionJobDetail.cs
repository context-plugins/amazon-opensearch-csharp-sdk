using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IngestionJobDetail
{
    /// <summary>
    /// The unique identifier of the ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionJobId")]
    public string? IngestionJobId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The unique identifier of the collection that the ingestion job belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionId")]
    public string? CollectionId { get; init; }

    /// <summary>
    /// The name of the ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionJobName")]
    public string? IngestionJobName { get; init; }

    /// <summary>
    /// The name of the index that documents are ingested into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The name of the index where documents that fail to be ingested are recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureIndexName")]
    public string? FailureIndexName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public IngestionJobSource? Source { get; init; }

    /// <summary>
    /// The current lifecycle status of the ingestion job. For example, CREATING, ACTIVE, COMPLETED, or CANCELLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The current processing state of the ingestion job. For example, SCANNING, INGESTION_IN_PROGRESS, or INGESTION_COMPLETE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistics")]
    public IngestionStatistics? Statistics { get; init; }

    /// <summary>
    /// The revision number of the ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public int? Revision { get; init; }

    /// <summary>
    /// The date and time when the ingestion job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the ingestion job was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The reasons that the ingestion job reached a terminal failure state, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<IngestionFailureReason>? FailureReasons { get; init; }

    /// <summary>
    /// Active alerts about operational issues that currently affect the ingestion job. Alerts are cleared when the issue is resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeAlerts")]
    public IReadOnlyList<IngestionAlert>? ActiveAlerts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestionJobDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IngestionJobId.ValueEquals(other.IngestionJobId)
            && Arn.ValueEquals(other.Arn)
            && CollectionId.ValueEquals(other.CollectionId)
            && IngestionJobName.ValueEquals(other.IngestionJobName)
            && IndexName.ValueEquals(other.IndexName)
            && FailureIndexName.ValueEquals(other.FailureIndexName)
            && Source.ValueEquals(other.Source)
            && Status.ValueEquals(other.Status)
            && State.ValueEquals(other.State)
            && Statistics.ValueEquals(other.Statistics)
            && Revision.ValueEquals(other.Revision)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FailureReasons.ValueEquals(other.FailureReasons)
            && ActiveAlerts.ValueEquals(other.ActiveAlerts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IngestionJobId);
        hash.AddValue(Arn);
        hash.AddValue(CollectionId);
        hash.AddValue(IngestionJobName);
        hash.AddValue(IndexName);
        hash.AddValue(FailureIndexName);
        hash.AddValue(Source);
        hash.AddValue(Status);
        hash.AddValue(State);
        hash.AddValue(Statistics);
        hash.AddValue(Revision);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FailureReasons);
        hash.AddValue(ActiveAlerts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
