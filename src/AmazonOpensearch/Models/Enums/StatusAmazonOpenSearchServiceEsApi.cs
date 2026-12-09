using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The overall status of the domain configuration change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceEsApi>))]
public sealed class StatusAmazonOpenSearchServiceEsApi : OpenStringEnum<StatusAmazonOpenSearchServiceEsApi>
{
    private StatusAmazonOpenSearchServiceEsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceEsApi Pending = new("PENDING");

    public static readonly StatusAmazonOpenSearchServiceEsApi Processing = new("PROCESSING");

    public static readonly StatusAmazonOpenSearchServiceEsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonOpenSearchServiceEsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onProcessing,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
