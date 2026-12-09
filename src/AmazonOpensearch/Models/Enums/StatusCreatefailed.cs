using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreatefailed>))]
public sealed class StatusCreatefailed : OpenStringEnum<StatusCreatefailed>
{
    private StatusCreatefailed(string value) : base(value)
    {
    }

    public static readonly StatusCreatefailed Creating = new("CREATING");

    public static readonly StatusCreatefailed CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCreatefailed Active = new("ACTIVE");

    public static readonly StatusCreatefailed Updating = new("UPDATING");

    public static readonly StatusCreatefailed UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusCreatefailed Deleting = new("DELETING");

    public static readonly StatusCreatefailed DeleteFailed = new("DELETE_FAILED");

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
