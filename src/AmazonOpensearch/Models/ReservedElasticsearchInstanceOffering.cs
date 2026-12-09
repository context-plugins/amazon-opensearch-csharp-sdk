using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record ReservedElasticsearchInstanceOffering
{
    /// <summary>
    /// The Elasticsearch reserved instance offering identifier.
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
    /// The duration, in seconds, for which the offering will reserve the Elasticsearch instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The upfront fixed charge you will pay to purchase the specific reserved Elasticsearch instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The rate you are charged for each hour the domain that is using the offering is running.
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
    /// Payment option for the reserved Elasticsearch instance offering
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOption? PaymentOption { get; init; }

    /// <summary>
    /// The charge to your account regardless of whether you are creating any domains using the instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedElasticsearchInstanceOffering? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedElasticsearchInstanceOfferingId.ValueEquals(other.ReservedElasticsearchInstanceOfferingId)
            && ElasticsearchInstanceType.ValueEquals(other.ElasticsearchInstanceType)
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
        hash.AddValue(ReservedElasticsearchInstanceOfferingId);
        hash.AddValue(ElasticsearchInstanceType);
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
