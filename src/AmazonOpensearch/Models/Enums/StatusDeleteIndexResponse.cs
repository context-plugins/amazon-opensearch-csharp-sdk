using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status of the index deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteIndexResponse>))]
public sealed class StatusDeleteIndexResponse : OpenStringEnum<StatusDeleteIndexResponse>
{
    private StatusDeleteIndexResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteIndexResponse Created = new("CREATED");

    public static readonly StatusDeleteIndexResponse Updated = new("UPDATED");

    public static readonly StatusDeleteIndexResponse Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onUpdated,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Updated => onUpdated(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onUpdated, Action onDeleted, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Updated) onUpdated();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
