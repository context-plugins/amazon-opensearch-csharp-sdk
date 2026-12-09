using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the traffic shift.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTrafficSplitOptions>))]
public sealed class StatusTrafficSplitOptions : OpenStringEnum<StatusTrafficSplitOptions>
{
    private StatusTrafficSplitOptions(string value) : base(value)
    {
    }

    public static readonly StatusTrafficSplitOptions InProgress = new("InProgress");

    public static readonly StatusTrafficSplitOptions Completed = new("Completed");

    public static readonly StatusTrafficSplitOptions Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
