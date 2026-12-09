using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The severity of the action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityScheduledAction>))]
public sealed class SeverityScheduledAction : OpenStringEnum<SeverityScheduledAction>
{
    private SeverityScheduledAction(string value) : base(value)
    {
    }

    public static readonly SeverityScheduledAction High = new("HIGH");

    public static readonly SeverityScheduledAction Medium = new("MEDIUM");

    public static readonly SeverityScheduledAction Low = new("LOW");

    public TResult Match<TResult>(Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onMedium, Action onLow, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
