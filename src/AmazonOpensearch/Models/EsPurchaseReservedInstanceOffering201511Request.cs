using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record EsPurchaseReservedInstanceOffering201511Request
{
    /// <summary>
    /// The ID of the reserved Elasticsearch instance offering to purchase.
    /// </summary>
    [JsonPropertyName("ReservedElasticsearchInstanceOfferingId")]
    public required string ReservedElasticsearchInstanceOfferingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A customer-specified identifier to track this reservation.
    /// </summary>
    [JsonPropertyName("ReservationName")]
    public required string ReservationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of Elasticsearch instances to reserve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
