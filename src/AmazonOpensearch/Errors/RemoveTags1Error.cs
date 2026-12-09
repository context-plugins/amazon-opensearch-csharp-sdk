using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class RemoveTags1Error : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private RemoveTags1Error(Optional<BaseException> baseExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static RemoveTags1Error AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default, default);

    private static RemoveTags1Error AsInternalException(InternalException value) =>
        new(default, Optional<InternalException>.Some(value), default);

    private static RemoveTags1Error AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RemoveTags1Error)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RemoveTags1Error)} holds no value.");
    }

    private static Task<RemoveTags1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RemoveTags1Error> Response { get; } = new(Create);
}
