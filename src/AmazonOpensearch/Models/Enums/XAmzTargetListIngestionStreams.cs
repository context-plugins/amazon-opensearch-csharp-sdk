using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIngestionStreams>))]
public sealed class XAmzTargetListIngestionStreams : OpenStringEnum<XAmzTargetListIngestionStreams>
{
    private XAmzTargetListIngestionStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIngestionStreams OpenSearchServerlessListIngestionStreams = new(
        "OpenSearchServerless.ListIngestionStreams");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessListIngestionStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessListIngestionStreams => onOpenSearchServerlessListIngestionStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessListIngestionStreams, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessListIngestionStreams) onOpenSearchServerlessListIngestionStreams();
        else otherwise(Value);
    }
}
