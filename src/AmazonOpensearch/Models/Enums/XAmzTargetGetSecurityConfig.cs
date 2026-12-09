using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSecurityConfig>))]
public sealed class XAmzTargetGetSecurityConfig : OpenStringEnum<XAmzTargetGetSecurityConfig>
{
    private XAmzTargetGetSecurityConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSecurityConfig OpenSearchServerlessGetSecurityConfig = new(
        "OpenSearchServerless.GetSecurityConfig");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetSecurityConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetSecurityConfig => onOpenSearchServerlessGetSecurityConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetSecurityConfig, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetSecurityConfig) onOpenSearchServerlessGetSecurityConfig();
        else otherwise(Value);
    }
}
