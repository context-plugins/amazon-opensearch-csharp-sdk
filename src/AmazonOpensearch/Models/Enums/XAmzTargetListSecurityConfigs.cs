using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSecurityConfigs>))]
public sealed class XAmzTargetListSecurityConfigs : OpenStringEnum<XAmzTargetListSecurityConfigs>
{
    private XAmzTargetListSecurityConfigs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSecurityConfigs OpenSearchServerlessListSecurityConfigs = new(
        "OpenSearchServerless.ListSecurityConfigs");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListSecurityConfigs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListSecurityConfigs => onOpenSearchServerlessListSecurityConfigs(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListSecurityConfigs, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListSecurityConfigs) onOpenSearchServerlessListSecurityConfigs();
        else otherwise(Value);
    }
}
