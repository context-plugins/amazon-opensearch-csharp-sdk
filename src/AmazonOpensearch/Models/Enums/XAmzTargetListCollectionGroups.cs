using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCollectionGroups>))]
public sealed class XAmzTargetListCollectionGroups : OpenStringEnum<XAmzTargetListCollectionGroups>
{
    private XAmzTargetListCollectionGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCollectionGroups OpenSearchServerlessListCollectionGroups = new(
        "OpenSearchServerless.ListCollectionGroups");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListCollectionGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListCollectionGroups => onOpenSearchServerlessListCollectionGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListCollectionGroups, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListCollectionGroups) onOpenSearchServerlessListCollectionGroups();
        else otherwise(Value);
    }
}
