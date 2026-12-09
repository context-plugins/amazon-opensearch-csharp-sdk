using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The severity of the Auto-Tune action. Valid values are LOW, MEDIUM, and HIGH.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityAmazonOpenSearchServiceEsApi>))]
public sealed class SeverityAmazonOpenSearchServiceEsApi : OpenStringEnum<SeverityAmazonOpenSearchServiceEsApi>
{
    private SeverityAmazonOpenSearchServiceEsApi(string value) : base(value)
    {
    }

    public static readonly SeverityAmazonOpenSearchServiceEsApi Low = new("LOW");

    public static readonly SeverityAmazonOpenSearchServiceEsApi Medium = new("MEDIUM");

    public static readonly SeverityAmazonOpenSearchServiceEsApi High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
