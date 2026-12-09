using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record PurchaseReservedInstanceOfferingResponse
{
    /// <summary>
    /// The ID of the Reserved Instance offering that was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstanceId")]
    public string? ReservedInstanceId { get; init; }

    /// <summary>
    /// The customer-specified identifier used to track this reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationName")]
    public string? ReservationName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
