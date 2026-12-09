using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIngestionStream>))]
public sealed class XAmzTargetDeleteIngestionStream : OpenStringEnum<XAmzTargetDeleteIngestionStream>
{
    private XAmzTargetDeleteIngestionStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIngestionStream OpenSearchServerlessDeleteIngestionStream = new(
        "OpenSearchServerless.DeleteIngestionStream");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessDeleteIngestionStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessDeleteIngestionStream => onOpenSearchServerlessDeleteIngestionStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessDeleteIngestionStream, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessDeleteIngestionStream) onOpenSearchServerlessDeleteIngestionStream();
        else otherwise(Value);
    }
}
