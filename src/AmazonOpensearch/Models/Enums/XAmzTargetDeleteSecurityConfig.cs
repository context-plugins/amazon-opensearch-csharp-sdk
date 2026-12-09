using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSecurityConfig>))]
public sealed class XAmzTargetDeleteSecurityConfig : OpenStringEnum<XAmzTargetDeleteSecurityConfig>
{
    private XAmzTargetDeleteSecurityConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSecurityConfig OpenSearchServerlessDeleteSecurityConfig = new(
        "OpenSearchServerless.DeleteSecurityConfig");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteSecurityConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteSecurityConfig => onOpenSearchServerlessDeleteSecurityConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteSecurityConfig, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteSecurityConfig) onOpenSearchServerlessDeleteSecurityConfig();
        else otherwise(Value);
    }
}
