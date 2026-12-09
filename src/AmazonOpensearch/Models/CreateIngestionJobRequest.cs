using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateIngestionJobRequest
{
    /// <summary>
    /// The unique identifier of the collection to ingest data into.
    /// </summary>
    [JsonPropertyName("collectionId")]
    public required string CollectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the ingestion job. The name must be unique within the collection.
    /// </summary>
    [JsonPropertyName("ingestionJobName")]
    public required string IngestionJobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the index to ingest documents into.
    /// </summary>
    [JsonPropertyName("indexName")]
    public required string IndexName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the index where documents that fail to be ingested are recorded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureIndexName")]
    public string? FailureIndexName { get; init; }

    [JsonPropertyName("source")]
    public required IngestionJobSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An arbitrary set of tags (key–value pairs) to associate with the ingestion job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AossTag>? Tags { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateIngestionJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CollectionId.ValueEquals(other.CollectionId)
            && IngestionJobName.ValueEquals(other.IngestionJobName)
            && IndexName.ValueEquals(other.IndexName)
            && FailureIndexName.ValueEquals(other.FailureIndexName)
            && Source.ValueEquals(other.Source)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CollectionId);
        hash.AddValue(IngestionJobName);
        hash.AddValue(IndexName);
        hash.AddValue(FailureIndexName);
        hash.AddValue(Source);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
