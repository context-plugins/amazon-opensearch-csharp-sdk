using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSecurityPolicy>))]
public sealed class XAmzTargetGetSecurityPolicy : OpenStringEnum<XAmzTargetGetSecurityPolicy>
{
    private XAmzTargetGetSecurityPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSecurityPolicy OpenSearchServerlessGetSecurityPolicy = new(
        "OpenSearchServerless.GetSecurityPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetSecurityPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetSecurityPolicy => onOpenSearchServerlessGetSecurityPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetSecurityPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetSecurityPolicy) onOpenSearchServerlessGetSecurityPolicy();
        else otherwise(Value);
    }
}
