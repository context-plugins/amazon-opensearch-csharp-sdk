using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceIndexApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceIndexApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceIndexApi>
{
    private XAmzTargetAmazonOpenSearchServiceIndexApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceIndexApi OpenSearchServerlessCreateIndex = new(
        "OpenSearchServerless.CreateIndex");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateIndex, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateIndex => onOpenSearchServerlessCreateIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateIndex, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateIndex) onOpenSearchServerlessCreateIndex();
        else otherwise(Value);
    }
}
