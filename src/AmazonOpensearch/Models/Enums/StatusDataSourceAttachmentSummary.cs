using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the data source attachment. Valid values are PENDING, ATTACHED, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDataSourceAttachmentSummary>))]
public sealed class StatusDataSourceAttachmentSummary : OpenStringEnum<StatusDataSourceAttachmentSummary>
{
    private StatusDataSourceAttachmentSummary(string value) : base(value)
    {
    }

    public static readonly StatusDataSourceAttachmentSummary Pending = new("PENDING");

    public static readonly StatusDataSourceAttachmentSummary Attached = new("ATTACHED");

    public static readonly StatusDataSourceAttachmentSummary Failed = new("FAILED");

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
