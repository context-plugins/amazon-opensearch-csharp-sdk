using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ReservedElasticsearchInstance
{
    /// <summary>
    /// The customer-specified identifier to track this reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationName")]
    public string? ReservationName { get; init; }

    /// <summary>
    /// The unique identifier for the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedElasticsearchInstanceId")]
    public string? ReservedElasticsearchInstanceId { get; init; }

    /// <summary>
    /// The offering identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedElasticsearchInstanceOfferingId")]
    public string? ReservedElasticsearchInstanceOfferingId { get; init; }

    /// <summary>
    /// The Elasticsearch instance type offered by the reserved instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchInstanceType")]
    public ElasticsearchInstanceType? ElasticsearchInstanceType { get; init; }

    /// <summary>
    /// The time the reservation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The duration, in seconds, for which the Elasticsearch instance is reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The upfront fixed charge you will paid to purchase the specific reserved Elasticsearch instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The rate you are charged for each hour for the domain that is using this reserved instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsagePrice")]
    public double? UsagePrice { get; init; }

    /// <summary>
    /// The currency code for the reserved Elasticsearch instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// The number of Elasticsearch instances that have been reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchInstanceCount")]
    public int? ElasticsearchInstanceCount { get; init; }

    /// <summary>
    /// The state of the reserved Elasticsearch instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The payment option as defined in the reserved Elasticsearch instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionReservedElasticsearchInstance? PaymentOption { get; init; }

    /// <summary>
    /// The charge to your account regardless of whether you are creating any domains using the instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedElasticsearchInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservationName.ValueEquals(other.ReservationName)
            && ReservedElasticsearchInstanceId.ValueEquals(other.ReservedElasticsearchInstanceId)
            && ReservedElasticsearchInstanceOfferingId.ValueEquals(other.ReservedElasticsearchInstanceOfferingId)
            && ElasticsearchInstanceType.ValueEquals(other.ElasticsearchInstanceType)
            && StartTime.ValueEquals(other.StartTime)
            && Duration.ValueEquals(other.Duration)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && CurrencyCode.ValueEquals(other.CurrencyCode)
            && ElasticsearchInstanceCount.ValueEquals(other.ElasticsearchInstanceCount)
            && State.ValueEquals(other.State)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservationName);
        hash.AddValue(ReservedElasticsearchInstanceId);
        hash.AddValue(ReservedElasticsearchInstanceOfferingId);
        hash.AddValue(ElasticsearchInstanceType);
        hash.AddValue(StartTime);
        hash.AddValue(Duration);
        hash.AddValue(FixedPrice);
        hash.AddValue(UsagePrice);
        hash.AddValue(CurrencyCode);
        hash.AddValue(ElasticsearchInstanceCount);
        hash.AddValue(State);
        hash.AddValue(PaymentOption);
        hash.AddValue(RecurringCharges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
