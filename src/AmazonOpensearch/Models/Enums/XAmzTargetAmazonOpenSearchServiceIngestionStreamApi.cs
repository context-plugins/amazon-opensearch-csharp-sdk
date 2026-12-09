using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonOpenSearchServiceIngestionStreamApi>))]
public sealed class XAmzTargetAmazonOpenSearchServiceIngestionStreamApi : OpenStringEnum<XAmzTargetAmazonOpenSearchServiceIngestionStreamApi>
{
    private XAmzTargetAmazonOpenSearchServiceIngestionStreamApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonOpenSearchServiceIngestionStreamApi OpenSearchServerlessCreateIngestionStream = new(
        "OpenSearchServerless.CreateIngestionStream");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessCreateIngestionStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessCreateIngestionStream => onOpenSearchServerlessCreateIngestionStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessCreateIngestionStream, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessCreateIngestionStream) onOpenSearchServerlessCreateIngestionStream();
        else otherwise(Value);
    }
}
