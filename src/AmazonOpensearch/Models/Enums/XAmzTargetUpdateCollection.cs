using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCollection>))]
public sealed class XAmzTargetUpdateCollection : OpenStringEnum<XAmzTargetUpdateCollection>
{
    private XAmzTargetUpdateCollection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCollection OpenSearchServerlessUpdateCollection = new(
        "OpenSearchServerless.UpdateCollection");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessUpdateCollection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessUpdateCollection => onOpenSearchServerlessUpdateCollection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessUpdateCollection, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessUpdateCollection) onOpenSearchServerlessUpdateCollection();
        else otherwise(Value);
    }
}
