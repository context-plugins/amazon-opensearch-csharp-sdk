using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAccountSettings>))]
public sealed class XAmzTargetUpdateAccountSettings : OpenStringEnum<XAmzTargetUpdateAccountSettings>
{
    private XAmzTargetUpdateAccountSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAccountSettings OpenSearchServerlessUpdateAccountSettings = new(
        "OpenSearchServerless.UpdateAccountSettings");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateAccountSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateAccountSettings => onOpenSearchServerlessUpdateAccountSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateAccountSettings, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateAccountSettings) onOpenSearchServerlessUpdateAccountSettings();
        else otherwise(Value);
    }
}
