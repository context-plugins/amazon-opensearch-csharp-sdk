using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the insight. Possible values are ACTIVE, RESOLVED, and DISMISSED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInsight>))]
public sealed class StatusInsight : OpenStringEnum<StatusInsight>
{
    private StatusInsight(string value) : base(value)
    {
    }

    public static readonly StatusInsight Active = new("ACTIVE");

    public static readonly StatusInsight Resolved = new("RESOLVED");

    public static readonly StatusInsight Dismissed = new("DISMISSED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onResolved,
        Func<TResult> onDismissed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Resolved => onResolved(),
            _ when this == Dismissed => onDismissed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onResolved, Action onDismissed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Resolved) onResolved();
        else if (this == Dismissed) onDismissed();
        else otherwise(Value);
    }
}
