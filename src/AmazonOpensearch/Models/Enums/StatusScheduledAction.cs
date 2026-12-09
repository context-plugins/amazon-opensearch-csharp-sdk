using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the scheduled action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusScheduledAction>))]
public sealed class StatusScheduledAction : OpenStringEnum<StatusScheduledAction>
{
    private StatusScheduledAction(string value) : base(value)
    {
    }

    public static readonly StatusScheduledAction PendingUpdate = new("PENDING_UPDATE");

    public static readonly StatusScheduledAction InProgress = new("IN_PROGRESS");

    public static readonly StatusScheduledAction Failed = new("FAILED");

    public static readonly StatusScheduledAction Completed = new("COMPLETED");

    public static readonly StatusScheduledAction NotEligible = new("NOT_ELIGIBLE");

    public static readonly StatusScheduledAction Eligible = new("ELIGIBLE");

    public TResult Match<TResult>(Func<TResult> onPendingUpdate,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onNotEligible,
        Func<TResult> onEligible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingUpdate => onPendingUpdate(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == NotEligible => onNotEligible(),
            _ when this == Eligible => onEligible(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingUpdate,
        Action onInProgress,
        Action onFailed,
        Action onCompleted,
        Action onNotEligible,
        Action onEligible,
        Action<string> otherwise)
    {
        if (this == PendingUpdate) onPendingUpdate();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == NotEligible) onNotEligible();
        else if (this == Eligible) onEligible();
        else otherwise(Value);
    }
}
