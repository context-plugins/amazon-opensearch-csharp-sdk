using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record GetIngestionJobRequest
{
    /// <summary>
    /// The unique identifier of the collection that the ingestion job belongs to.
    /// </summary>
    [JsonPropertyName("collectionId")]
    public required string CollectionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the ingestion job to retrieve.
    /// </summary>
    [JsonPropertyName("ingestionJobId")]
    public required string IngestionJobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
