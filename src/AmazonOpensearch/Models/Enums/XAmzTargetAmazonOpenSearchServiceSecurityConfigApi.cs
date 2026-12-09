using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceSecurityConfigApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceSecurityConfigApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceSecurityConfigApi>
{
    private XAmzTargetAmazonOpenSearchServiceSecurityConfigApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceSecurityConfigApi OpenSearchServerlessCreateSecurityConfig = new(
        "OpenSearchServerless.CreateSecurityConfig");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateSecurityConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateSecurityConfig => onOpenSearchServerlessCreateSecurityConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateSecurityConfig, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateSecurityConfig) onOpenSearchServerlessCreateSecurityConfig();
        else otherwise(Value);
    }
}
