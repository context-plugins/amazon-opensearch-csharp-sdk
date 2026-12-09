using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The payment option as defined in the Reserved Instance offering.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOptionReservedInstance>))]
public sealed class PaymentOptionReservedInstance : OpenStringEnum<PaymentOptionReservedInstance>
{
    private PaymentOptionReservedInstance(string value) : base(value)
    {
    }

    public static readonly PaymentOptionReservedInstance AllUpfront = new("ALL_UPFRONT");

    public static readonly PaymentOptionReservedInstance PartialUpfront = new("PARTIAL_UPFRONT");

    public static readonly PaymentOptionReservedInstance NoUpfront = new("NO_UPFRONT");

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
