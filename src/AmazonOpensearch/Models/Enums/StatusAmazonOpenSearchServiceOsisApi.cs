using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The overall status of the pipeline configuration change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceOsisApi>))]
public sealed class StatusAmazonOpenSearchServiceOsisApi : OpenStringEnum<StatusAmazonOpenSearchServiceOsisApi>
{
    private StatusAmazonOpenSearchServiceOsisApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceOsisApi Pending = new("PENDING");

    public static readonly StatusAmazonOpenSearchServiceOsisApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonOpenSearchServiceOsisApi Completed = new("COMPLETED");

    public static readonly StatusAmazonOpenSearchServiceOsisApi Failed = new("FAILED");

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
