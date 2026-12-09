using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// Payment option for the Reserved Instance offering
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOptionAmazonOpenSearchServiceOpenSearchApi>))]
public sealed class PaymentOptionAmazonOpenSearchServiceOpenSearchApi : OpenStringEnum<PaymentOptionAmazonOpenSearchServiceOpenSearchApi>
{
    private PaymentOptionAmazonOpenSearchServiceOpenSearchApi(string value) : base(value)
    {
    }

    public static readonly PaymentOptionAmazonOpenSearchServiceOpenSearchApi AllUpfront = new("ALL_UPFRONT");

    public static readonly PaymentOptionAmazonOpenSearchServiceOpenSearchApi PartialUpfront = new("PARTIAL_UPFRONT");

    public static readonly PaymentOptionAmazonOpenSearchServiceOpenSearchApi NoUpfront = new("NO_UPFRONT");

    public TResult Match<TResult>(Func<TResult> onAllUpfront,
        Func<TResult> onPartialUpfront,
        Func<TResult> onNoUpfront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllUpfront => onAllUpfront(),
            _ when this == PartialUpfront => onPartialUpfront(),
            _ when this == NoUpfront => onNoUpfront(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllUpfront, Action onPartialUpfront, Action onNoUpfront, Action<string> otherwise)
    {
        if (this == AllUpfront) onAllUpfront();
        else if (this == PartialUpfront) onPartialUpfront();
        else if (this == NoUpfront) onNoUpfront();
        else otherwise(Value);
    }
}
