using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record DeleteIngestionStreamResponse
{
    /// <summary>
    /// The unique identifier of the deleted ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionStreamId")]
    public string? IngestionStreamId { get; init; }

    /// <summary>
    /// The unique identifier of the collection that the ingestion stream belonged to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionId")]
    public string? CollectionId { get; init; }

    /// <summary>
    /// The name of the deleted ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingestionStreamName")]
    public string? IngestionStreamName { get; init; }

    /// <summary>
    /// The current status of the ingestion stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
