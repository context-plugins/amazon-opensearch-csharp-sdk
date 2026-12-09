using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCollections>))]
public sealed class XAmzTargetListCollections : OpenStringEnum<XAmzTargetListCollections>
{
    private XAmzTargetListCollections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCollections OpenSearchServerlessListCollections = new(
        "OpenSearchServerless.ListCollections");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListCollections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListCollections => onOpenSearchServerlessListCollections(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListCollections, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListCollections) onOpenSearchServerlessListCollections();
        else otherwise(Value);
    }
}
