using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListDomainMaintenances>))]
public sealed class StatusListDomainMaintenances : OpenStringEnum<StatusListDomainMaintenances>
{
    private StatusListDomainMaintenances(string value) : base(value)
    {
    }

    public static readonly StatusListDomainMaintenances Pending = new("PENDING");

    public static readonly StatusListDomainMaintenances InProgress = new("IN_PROGRESS");

    public static readonly StatusListDomainMaintenances Completed = new("COMPLETED");

    public static readonly StatusListDomainMaintenances Failed = new("FAILED");

    public static readonly StatusListDomainMaintenances TimedOut = new("TIMED_OUT");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onTimedOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == TimedOut => onTimedOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action onTimedOut,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == TimedOut) onTimedOut();
        else otherwise(Value);
    }
}
