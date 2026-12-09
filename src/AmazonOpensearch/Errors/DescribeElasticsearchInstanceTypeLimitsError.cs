using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class DescribeElasticsearchInstanceTypeLimitsError : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<InvalidTypeException> _invalidTypeExceptionValue;

    private DescribeElasticsearchInstanceTypeLimitsError(Optional<BaseException> baseExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<InvalidTypeException> invalidTypeExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
        _internalExceptionValue = internalExceptionValue;
        _invalidTypeExceptionValue = invalidTypeExceptionValue;
    }

    private static DescribeElasticsearchInstanceTypeLimitsError AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default, default, default);

    private static DescribeElasticsearchInstanceTypeLimitsError AsInternalException(InternalException value) =>
        new(default, Optional<InternalException>.Some(value), default, default);

    private static DescribeElasticsearchInstanceTypeLimitsError AsInvalidTypeException(InvalidTypeException value) =>
        new(default, default, Optional<InvalidTypeException>.Some(value), default);

    private static DescribeElasticsearchInstanceTypeLimitsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value) =>
        _invalidTypeExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException,
        Func<InternalException, TResult> onInternalException,
        Func<InvalidTypeException, TResult> onInvalidTypeException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetInvalidTypeException(out var invalidTypeExceptionValue) => onInvalidTypeException(
                invalidTypeExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeElasticsearchInstanceTypeLimitsError)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException,
        Action<InternalException> onInternalException,
        Action<InvalidTypeException> onInvalidTypeException,
        Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetInvalidTypeException(out var invalidTypeExceptionValue)) onInvalidTypeException(
            invalidTypeExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DescribeElasticsearchInstanceTypeLimitsError)} holds no value.");
    }

    private static Task<DescribeElasticsearchInstanceTypeLimitsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            409 => response.Json<InvalidTypeException>().As(AsInvalidTypeException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeElasticsearchInstanceTypeLimitsError> Response { get; } = new(Create);
}
