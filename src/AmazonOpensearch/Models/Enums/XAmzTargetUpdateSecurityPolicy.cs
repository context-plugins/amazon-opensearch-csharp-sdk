using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSecurityPolicy>))]
public sealed class XAmzTargetUpdateSecurityPolicy : OpenStringEnum<XAmzTargetUpdateSecurityPolicy>
{
    private XAmzTargetUpdateSecurityPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSecurityPolicy OpenSearchServerlessUpdateSecurityPolicy = new(
        "OpenSearchServerless.UpdateSecurityPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateSecurityPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateSecurityPolicy => onOpenSearchServerlessUpdateSecurityPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateSecurityPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateSecurityPolicy) onOpenSearchServerlessUpdateSecurityPolicy();
        else otherwise(Value);
    }
}
