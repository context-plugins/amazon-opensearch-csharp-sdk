using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAccessPolicy>))]
public sealed class XAmzTargetDeleteAccessPolicy : OpenStringEnum<XAmzTargetDeleteAccessPolicy>
{
    private XAmzTargetDeleteAccessPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAccessPolicy OpenSearchServerlessDeleteAccessPolicy = new(
        "OpenSearchServerless.DeleteAccessPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteAccessPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteAccessPolicy => onOpenSearchServerlessDeleteAccessPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteAccessPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteAccessPolicy) onOpenSearchServerlessDeleteAccessPolicy();
        else otherwise(Value);
    }
}
