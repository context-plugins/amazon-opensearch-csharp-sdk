using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAccessPolicy>))]
public sealed class XAmzTargetUpdateAccessPolicy : OpenStringEnum<XAmzTargetUpdateAccessPolicy>
{
    private XAmzTargetUpdateAccessPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAccessPolicy OpenSearchServerlessUpdateAccessPolicy = new(
        "OpenSearchServerless.UpdateAccessPolicy");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateAccessPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateAccessPolicy => onOpenSearchServerlessUpdateAccessPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateAccessPolicy, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateAccessPolicy) onOpenSearchServerlessUpdateAccessPolicy();
        else otherwise(Value);
    }
}
