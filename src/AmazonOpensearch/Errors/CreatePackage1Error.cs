using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class CreatePackage1Error : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<InvalidTypeException> _invalidTypeExceptionValue;

    private CreatePackage1Error(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BaseException> baseExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<InvalidTypeException> invalidTypeExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _baseExceptionValue = baseExceptionValue;
        _internalExceptionValue = internalExceptionValue;
        _invalidTypeExceptionValue = invalidTypeExceptionValue;
    }

    private static CreatePackage1Error AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static CreatePackage1Error AsBaseException(BaseException value) =>
        new(default, Optional<BaseException>.Some(value), default, default, default);

    private static CreatePackage1Error AsInternalException(InternalException value) =>
        new(default, default, Optional<InternalException>.Some(value), default, default);

    private static CreatePackage1Error AsInvalidTypeException(InvalidTypeException value) =>
        new(default, default, default, Optional<InvalidTypeException>.Some(value), default);

    private static CreatePackage1Error AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value) =>
        _invalidTypeExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BaseException, TResult> onBaseException,
        Func<InternalException, TResult> onInternalException,
        Func<InvalidTypeException, TResult> onInvalidTypeException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetInvalidTypeException(out var invalidTypeExceptionValue) => onInvalidTypeException(
                invalidTypeExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePackage1Error)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BaseException> onBaseException,
        Action<InternalException> onInternalException,
        Action<InvalidTypeException> onInvalidTypeException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetInvalidTypeException(out var invalidTypeExceptionValue)) onInvalidTypeException(
            invalidTypeExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePackage1Error)} holds no value.");
    }

    private static Task<CreatePackage1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<InvalidTypeException>().As(AsInvalidTypeException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePackage1Error> Response { get; } = new(Create);
}
