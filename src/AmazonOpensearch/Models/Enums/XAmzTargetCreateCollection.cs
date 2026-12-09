using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCollection>))]
public sealed class XAmzTargetCreateCollection : OpenStringEnum<XAmzTargetCreateCollection>
{
    private XAmzTargetCreateCollection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCollection OpenSearchServerlessCreateCollection = new(
        "OpenSearchServerless.CreateCollection");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateCollection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateCollection => onOpenSearchServerlessCreateCollection(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateCollection, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateCollection) onOpenSearchServerlessCreateCollection();
        else otherwise(Value);
    }
}
