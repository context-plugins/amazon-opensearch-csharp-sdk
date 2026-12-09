using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The operation to perform on the package scope (e.g., add/remove/override users).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationPackagesUpdateScope202111Request>))]
public sealed class OperationPackagesUpdateScope202111Request : OpenStringEnum<OperationPackagesUpdateScope202111Request>
{
    private OperationPackagesUpdateScope202111Request(string value) : base(value)
    {
    }

    public static readonly OperationPackagesUpdateScope202111Request Add = new("ADD");

    public static readonly OperationPackagesUpdateScope202111Request Override = new("OVERRIDE");

    public static readonly OperationPackagesUpdateScope202111Request Remove = new("REMOVE");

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
