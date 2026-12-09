using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIngestionStream>))]
public sealed class XAmzTargetGetIngestionStream : OpenStringEnum<XAmzTargetGetIngestionStream>
{
    private XAmzTargetGetIngestionStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIngestionStream OpenSearchServerlessGetIngestionStream = new(
        "OpenSearchServerless.GetIngestionStream");

    public TResult Match<TResult>(Func<TResult> onOpenSearchServerlessGetIngestionStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenSearchServerlessGetIngestionStream => onOpenSearchServerlessGetIngestionStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenSearchServerlessGetIngestionStream, Action<string> otherwise)
    {
        if (this == OpenSearchServerlessGetIngestionStream) onOpenSearchServerlessGetIngestionStream();
        else otherwise(Value);
    }
}
