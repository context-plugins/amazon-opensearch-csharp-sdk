using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ReservedInstanceOffering
{
    /// <summary>
    /// The unique identifier of the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstanceOfferingId")]
    public string? ReservedInstanceOfferingId { get; init; }

    /// <summary>
    /// The OpenSearch instance type offered by the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeReservedInstanceOffering? InstanceType { get; init; }

    /// <summary>
    /// The duration, in seconds, for which the offering will reserve the OpenSearch instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The upfront fixed charge you will pay to purchase the specific Reserved Instance offering.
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
    /// The currency code for the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// Payment option for the Reserved Instance offering
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionAmazonOpenSearchServiceOpenSearchApi? PaymentOption { get; init; }

    /// <summary>
    /// The recurring charge to your account, regardless of whether you creates any domains using the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstanceOffering? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedInstanceOfferingId.ValueEquals(other.ReservedInstanceOfferingId)
            && InstanceType.ValueEquals(other.InstanceType)
            && Duration.ValueEquals(other.Duration)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && CurrencyCode.ValueEquals(other.CurrencyCode)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservedInstanceOfferingId);
        hash.AddValue(InstanceType);
        hash.AddValue(Duration);
        hash.AddValue(FixedPrice);
        hash.AddValue(UsagePrice);
        hash.AddValue(CurrencyCode);
        hash.AddValue(PaymentOption);
        hash.AddValue(RecurringCharges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
