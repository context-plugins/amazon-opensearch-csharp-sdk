using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ReservedInstance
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
    [JsonPropertyName("ReservedInstanceId")]
    public string? ReservedInstanceId { get; init; }

    /// <summary>
    /// The unique identifier of the billing subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingSubscriptionId")]
    public int? BillingSubscriptionId { get; init; }

    /// <summary>
    /// The unique identifier of the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstanceOfferingId")]
    public string? ReservedInstanceOfferingId { get; init; }

    /// <summary>
    /// The OpenSearch instance type offered by theReserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeReservedInstance? InstanceType { get; init; }

    /// <summary>
    /// The date and time when the reservation was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The duration, in seconds, for which the OpenSearch instance is reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The upfront fixed charge you will paid to purchase the specific Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The hourly rate at which you're charged for the domain using this Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsagePrice")]
    public double? UsagePrice { get; init; }

    /// <summary>
    /// The currency code for the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// The number of OpenSearch instances that have been reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The state of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The payment option as defined in the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionReservedInstance? PaymentOption { get; init; }

    /// <summary>
    /// The recurring charge to your account, regardless of whether you create any domains using the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservationName.ValueEquals(other.ReservationName)
            && ReservedInstanceId.ValueEquals(other.ReservedInstanceId)
            && BillingSubscriptionId.ValueEquals(other.BillingSubscriptionId)
            && ReservedInstanceOfferingId.ValueEquals(other.ReservedInstanceOfferingId)
            && InstanceType.ValueEquals(other.InstanceType)
            && StartTime.ValueEquals(other.StartTime)
            && Duration.ValueEquals(other.Duration)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && CurrencyCode.ValueEquals(other.CurrencyCode)
            && InstanceCount.ValueEquals(other.InstanceCount)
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
        hash.AddValue(ReservedInstanceId);
        hash.AddValue(BillingSubscriptionId);
        hash.AddValue(ReservedInstanceOfferingId);
        hash.AddValue(InstanceType);
        hash.AddValue(StartTime);
        hash.AddValue(Duration);
        hash.AddValue(FixedPrice);
        hash.AddValue(UsagePrice);
        hash.AddValue(CurrencyCode);
        hash.AddValue(InstanceCount);
        hash.AddValue(State);
        hash.AddValue(PaymentOption);
        hash.AddValue(RecurringCharges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
