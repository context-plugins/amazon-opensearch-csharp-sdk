using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record IngestionStreamDetail
{
    /// <summary>
    /// The unique identifier of the ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionStreamId")]
    public string? IngestionStreamId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The unique identifier of the collection that the ingestion stream belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionId")]
    public string? CollectionId { get; init; }

    /// <summary>
    /// The name of the ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionStreamName")]
    public string? IngestionStreamName { get; init; }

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
    public IngestionStreamSource? Source { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that OpenSearch Serverless assumes to read data from the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The current lifecycle status of the ingestion stream. For example, CREATING, ACTIVE, or DELETING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The current processing state of the ingestion stream. For example, STARTING or INGESTION_IN_PROGRESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistics")]
    public IngestionStatistics? Statistics { get; init; }

    /// <summary>
    /// The revision number of the ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public int? Revision { get; init; }

    /// <summary>
    /// The date and time when the ingestion stream was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the ingestion stream was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The reasons that the ingestion stream reached a terminal failure state, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReasons")]
    public IReadOnlyList<IngestionFailureReason>? FailureReasons { get; init; }

    /// <summary>
    /// Active alerts about operational issues that currently affect the ingestion stream. Alerts are cleared when the issue is resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeAlerts")]
    public IReadOnlyList<IngestionAlert>? ActiveAlerts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IngestionStreamDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IngestionStreamId.ValueEquals(other.IngestionStreamId)
            && Arn.ValueEquals(other.Arn)
            && CollectionId.ValueEquals(other.CollectionId)
            && IngestionStreamName.ValueEquals(other.IngestionStreamName)
            && IndexName.ValueEquals(other.IndexName)
            && FailureIndexName.ValueEquals(other.FailureIndexName)
            && Source.ValueEquals(other.Source)
            && RoleArn.ValueEquals(other.RoleArn)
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
        hash.AddValue(IngestionStreamId);
        hash.AddValue(Arn);
        hash.AddValue(CollectionId);
        hash.AddValue(IngestionStreamName);
        hash.AddValue(IndexName);
        hash.AddValue(FailureIndexName);
        hash.AddValue(Source);
        hash.AddValue(RoleArn);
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
