using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PurchaseReservedElasticsearchInstanceOfferingResponse
{
    /// <summary>
    /// Details of the reserved Elasticsearch instance which was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedElasticsearchInstanceId")]
    public string? ReservedElasticsearchInstanceId { get; init; }

    /// <summary>
    /// The customer-specified identifier used to track this reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationName")]
    public string? ReservationName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
