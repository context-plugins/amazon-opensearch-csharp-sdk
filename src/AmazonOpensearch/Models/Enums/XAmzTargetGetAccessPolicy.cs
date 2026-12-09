using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAccessPolicy>))]
public sealed class XAmzTargetGetAccessPolicy : OpenStringEnum<XAmzTargetGetAccessPolicy>
{
    private XAmzTargetGetAccessPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAccessPolicy OpenSearchServerlessGetAccessPolicy = new(
        "OpenSearchServerless.GetAccessPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetAccessPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetAccessPolicy => onOpenSearchServerlessGetAccessPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetAccessPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetAccessPolicy) onOpenSearchServerlessGetAccessPolicy();
        else otherwise(Value);
    }
}
