using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSecurityConfig>))]
public sealed class XAmzTargetUpdateSecurityConfig : OpenStringEnum<XAmzTargetUpdateSecurityConfig>
{
    private XAmzTargetUpdateSecurityConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSecurityConfig OpenSearchServerlessUpdateSecurityConfig = new(
        "OpenSearchServerless.UpdateSecurityConfig");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateSecurityConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateSecurityConfig => onOpenSearchServerlessUpdateSecurityConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateSecurityConfig, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateSecurityConfig) onOpenSearchServerlessUpdateSecurityConfig();
        else otherwise(Value);
    }
}
