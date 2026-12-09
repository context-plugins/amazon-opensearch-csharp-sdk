using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAccountSettings>))]
public sealed class XAmzTargetGetAccountSettings : OpenStringEnum<XAmzTargetGetAccountSettings>
{
    private XAmzTargetGetAccountSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAccountSettings OpenSearchServerlessGetAccountSettings = new(
        "OpenSearchServerless.GetAccountSettings");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetAccountSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetAccountSettings => onOpenSearchServerlessGetAccountSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetAccountSettings, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetAccountSettings) onOpenSearchServerlessGetAccountSettings();
        else otherwise(Value);
    }
}
