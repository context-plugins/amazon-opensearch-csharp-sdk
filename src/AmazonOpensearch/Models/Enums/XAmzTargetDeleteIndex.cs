using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIndex>))]
public sealed class XAmzTargetDeleteIndex : OpenStringEnum<XAmzTargetDeleteIndex>
{
    private XAmzTargetDeleteIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIndex OpenSearchServerlessDeleteIndex = new(
        "OpenSearchServerless.DeleteIndex");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteIndex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteIndex => onOpenSearchServerlessDeleteIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteIndex, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteIndex) onOpenSearchServerlessDeleteIndex();
        else otherwise(Value);
    }
}
