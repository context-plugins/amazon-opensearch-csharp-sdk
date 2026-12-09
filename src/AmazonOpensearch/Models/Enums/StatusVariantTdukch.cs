using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the capability. Possible values: creating, create_failed, active, updating, update_failed, deleting, delete_failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantTdukch>))]
public sealed class StatusVariantTdukch : OpenStringEnum<StatusVariantTdukch>
{
    private StatusVariantTdukch(string value) : base(value)
    {
    }

    public static readonly StatusVariantTdukch Creating = new("creating");

    public static readonly StatusVariantTdukch CreateFailed = new("create_failed");

    public static readonly StatusVariantTdukch Active = new("active");

    public static readonly StatusVariantTdukch Updating = new("updating");

    public static readonly StatusVariantTdukch UpdateFailed = new("update_failed");

    public static readonly StatusVariantTdukch Deleting = new("deleting");

    public static readonly StatusVariantTdukch DeleteFailed = new("delete_failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onActive,
        Action onUpdating,
        Action onUpdateFailed,
        Action onDeleting,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
