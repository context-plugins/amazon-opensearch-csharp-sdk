using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the data source attachment. Valid values are PENDING (waiting for resources to become active), ATTACHED (successfully attached), and FAILED (attachment timed out or encountered a non-retryable error).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonOpenSearchServiceOperationsApi>))]
public sealed class StatusAmazonOpenSearchServiceOperationsApi : OpenStringEnum<StatusAmazonOpenSearchServiceOperationsApi>
{
    private StatusAmazonOpenSearchServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonOpenSearchServiceOperationsApi Pending = new("PENDING");

    public static readonly StatusAmazonOpenSearchServiceOperationsApi Attached = new("ATTACHED");

    public static readonly StatusAmazonOpenSearchServiceOperationsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAttached,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Attached => onAttached(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onAttached, Action onFailed, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Attached) onAttached();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
