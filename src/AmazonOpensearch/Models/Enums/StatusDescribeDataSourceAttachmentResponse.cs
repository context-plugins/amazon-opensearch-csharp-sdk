using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the data source attachment. Valid values are PENDING, ATTACHED, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeDataSourceAttachmentResponse>))]
public sealed class StatusDescribeDataSourceAttachmentResponse : OpenStringEnum<StatusDescribeDataSourceAttachmentResponse>
{
    private StatusDescribeDataSourceAttachmentResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeDataSourceAttachmentResponse Pending = new("PENDING");

    public static readonly StatusDescribeDataSourceAttachmentResponse Attached = new("ATTACHED");

    public static readonly StatusDescribeDataSourceAttachmentResponse Failed = new("FAILED");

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
