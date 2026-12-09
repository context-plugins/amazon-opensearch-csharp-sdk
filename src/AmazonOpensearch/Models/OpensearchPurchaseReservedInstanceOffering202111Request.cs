using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchPurchaseReservedInstanceOffering202111Request
{
    /// <summary>
    /// The ID of the Reserved Instance offering to purchase.
    /// </summary>
    [JsonPropertyName("ReservedInstanceOfferingId")]
    public required string ReservedInstanceOfferingId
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
    /// The number of OpenSearch instances to reserve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
