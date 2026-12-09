using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIndex>))]
public sealed class XAmzTargetGetIndex : OpenStringEnum<XAmzTargetGetIndex>
{
    private XAmzTargetGetIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIndex OpenSearchServerlessGetIndex = new("OpenSearchServerless.GetIndex");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetIndex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetIndex => onOpenSearchServerlessGetIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetIndex, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetIndex) onOpenSearchServerlessGetIndex();
        else otherwise(Value);
    }
}
