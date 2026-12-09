using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget OpenSearchServerlessCreateAccessPolicy = new(
        "OpenSearchServerless.CreateAccessPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateAccessPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateAccessPolicy => onOpenSearchServerlessCreateAccessPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateAccessPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateAccessPolicy) onOpenSearchServerlessCreateAccessPolicy();
        else otherwise(Value);
    }
}
