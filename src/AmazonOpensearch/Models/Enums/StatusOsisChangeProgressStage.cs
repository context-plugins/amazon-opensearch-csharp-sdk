using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the stage that the change is in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOsisChangeProgressStage>))]
public sealed class StatusOsisChangeProgressStage : OpenStringEnum<StatusOsisChangeProgressStage>
{
    private StatusOsisChangeProgressStage(string value) : base(value)
    {
    }

    public static readonly StatusOsisChangeProgressStage Pending = new("PENDING");

    public static readonly StatusOsisChangeProgressStage InProgress = new("IN_PROGRESS");

    public static readonly StatusOsisChangeProgressStage Completed = new("COMPLETED");

    public static readonly StatusOsisChangeProgressStage Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
