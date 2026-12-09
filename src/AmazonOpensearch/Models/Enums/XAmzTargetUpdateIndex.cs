using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateIndex>))]
public sealed class XAmzTargetUpdateIndex : OpenStringEnum<XAmzTargetUpdateIndex>
{
    private XAmzTargetUpdateIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateIndex OpenSearchServerlessUpdateIndex = new(
        "OpenSearchServerless.UpdateIndex");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateIndex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateIndex => onOpenSearchServerlessUpdateIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateIndex, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateIndex) onOpenSearchServerlessUpdateIndex();
        else otherwise(Value);
    }
}
