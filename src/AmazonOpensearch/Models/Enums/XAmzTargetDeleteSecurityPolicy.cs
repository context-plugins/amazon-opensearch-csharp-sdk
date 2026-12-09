using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSecurityPolicy>))]
public sealed class XAmzTargetDeleteSecurityPolicy : OpenStringEnum<XAmzTargetDeleteSecurityPolicy>
{
    private XAmzTargetDeleteSecurityPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSecurityPolicy OpenSearchServerlessDeleteSecurityPolicy = new(
        "OpenSearchServerless.DeleteSecurityPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteSecurityPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteSecurityPolicy => onOpenSearchServerlessDeleteSecurityPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteSecurityPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteSecurityPolicy) onOpenSearchServerlessDeleteSecurityPolicy();
        else otherwise(Value);
    }
}
