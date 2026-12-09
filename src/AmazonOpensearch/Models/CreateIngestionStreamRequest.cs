using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateIngestionStreamRequest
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
    /// The name of the ingestion stream. The name must be unique within the collection.
    /// </summary>
    [JsonPropertyName("ingestionStreamName")]
    public required string IngestionStreamName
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
    public required IngestionStreamSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that OpenSearch Serverless assumes to read data from the source. The role must be in the same account as the collection.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An arbitrary set of tags (key–value pairs) to associate with the ingestion stream.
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

    public virtual bool Equals(CreateIngestionStreamRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CollectionId.ValueEquals(other.CollectionId)
            && IngestionStreamName.ValueEquals(other.IngestionStreamName)
            && IndexName.ValueEquals(other.IndexName)
            && FailureIndexName.ValueEquals(other.FailureIndexName)
            && Source.ValueEquals(other.Source)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CollectionId);
        hash.AddValue(IngestionStreamName);
        hash.AddValue(IndexName);
        hash.AddValue(FailureIndexName);
        hash.AddValue(Source);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
