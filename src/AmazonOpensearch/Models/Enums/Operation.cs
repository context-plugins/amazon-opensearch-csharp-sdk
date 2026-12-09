using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The operation that was performed on the package scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operation>))]
public sealed class Operation : OpenStringEnum<Operation>
{
    private Operation(string value) : base(value)
    {
    }

    public static readonly Operation Add = new("ADD");

    public static readonly Operation Override = new("OVERRIDE");

    public static readonly Operation Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onOverride,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Override => onOverride(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onOverride, Action onRemove, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Override) onOverride();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
