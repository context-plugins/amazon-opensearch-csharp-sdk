using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of your service software update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatusAmazonOpenSearchServiceOpenSearchApi>))]
public sealed class UpdateStatusAmazonOpenSearchServiceOpenSearchApi : OpenStringEnum<UpdateStatusAmazonOpenSearchServiceOpenSearchApi>
{
    private UpdateStatusAmazonOpenSearchServiceOpenSearchApi(string value) : base(value)
    {
    }

    public static readonly UpdateStatusAmazonOpenSearchServiceOpenSearchApi PendingUpdate = new("PENDING_UPDATE");

    public static readonly UpdateStatusAmazonOpenSearchServiceOpenSearchApi InProgress = new("IN_PROGRESS");

    public static readonly UpdateStatusAmazonOpenSearchServiceOpenSearchApi Completed = new("COMPLETED");

    public static readonly UpdateStatusAmazonOpenSearchServiceOpenSearchApi NotEligible = new("NOT_ELIGIBLE");

    public static readonly UpdateStatusAmazonOpenSearchServiceOpenSearchApi Eligible = new("ELIGIBLE");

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
