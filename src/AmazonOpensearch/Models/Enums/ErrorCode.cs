using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The code associated with the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode EndpointNotFound = new("ENDPOINT_NOT_FOUND");

    public static readonly ErrorCode ServerError = new("SERVER_ERROR");

    public TResult Match<TResult>(Func<TResult> onEndpointNotFound,
        Func<TResult> onServerError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EndpointNotFound => onEndpointNotFound(),
            _ when this == ServerError => onServerError(),
            _ => otherwise(Value)
        };

    public void Match(Action onEndpointNotFound, Action onServerError, Action<string> otherwise)
    {
        if (this == EndpointNotFound) onEndpointNotFound();
        else if (this == ServerError) onServerError();
        else otherwise(Value);
    }
}
