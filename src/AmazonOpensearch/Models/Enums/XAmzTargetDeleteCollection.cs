using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCollection>))]
public sealed class XAmzTargetDeleteCollection : OpenStringEnum<XAmzTargetDeleteCollection>
{
    private XAmzTargetDeleteCollection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCollection OpenSearchServerlessDeleteCollection = new(
        "OpenSearchServerless.DeleteCollection");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteCollection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteCollection => onOpenSearchServerlessDeleteCollection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteCollection, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteCollection) onOpenSearchServerlessDeleteCollection();
        else otherwise(Value);
    }
}
