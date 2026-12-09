using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of your service software update. This field can take the following values: ELIGIBLE, PENDING_UPDATE, IN_PROGRESS, COMPLETED, and NOT_ELIGIBLE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus PendingUpdate = new("PENDING_UPDATE");

    public static readonly UpdateStatus InProgress = new("IN_PROGRESS");

    public static readonly UpdateStatus Completed = new("COMPLETED");

    public static readonly UpdateStatus NotEligible = new("NOT_ELIGIBLE");

    public static readonly UpdateStatus Eligible = new("ELIGIBLE");

    public TResult Match<TResult>(Func<TResult> onPendingUpdate,
        Func<TResult> onInProgress,
        Func<TResult> onCompleted,
        Func<TResult> onNotEligible,
        Func<TResult> onEligible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingUpdate => onPendingUpdate(),
            _ when this == InProgress => onInProgress(),
            _ when this == Completed => onCompleted(),
            _ when this == NotEligible => onNotEligible(),
            _ when this == Eligible => onEligible(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingUpdate,
        Action onInProgress,
        Action onCompleted,
        Action onNotEligible,
        Action onEligible,
        Action<string> otherwise)
    {
        if (this == PendingUpdate) onPendingUpdate();
        else if (this == InProgress) onInProgress();
        else if (this == Completed) onCompleted();
        else if (this == NotEligible) onNotEligible();
        else if (this == Eligible) onEligible();
        else otherwise(Value);
    }
}
