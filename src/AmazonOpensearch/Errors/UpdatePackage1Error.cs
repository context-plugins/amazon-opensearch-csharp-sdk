using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class UpdatePackage1Error : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private UpdatePackage1Error(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BaseException> baseExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _baseExceptionValue = baseExceptionValue;
        _internalExceptionValue = internalExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
    }

    private static UpdatePackage1Error AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static UpdatePackage1Error AsBaseException(BaseException value) =>
        new(default, Optional<BaseException>.Some(value), default, default, default);

    private static UpdatePackage1Error AsInternalException(InternalException value) =>
        new(default, default, Optional<InternalException>.Some(value), default, default);

    private static UpdatePackage1Error AsLimitExceededException(LimitExceededException value) =>
        new(default, default, default, Optional<LimitExceededException>.Some(value), default);

    private static UpdatePackage1Error AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BaseException, TResult> onBaseException,
        Func<InternalException, TResult> onInternalException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdatePackage1Error)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BaseException> onBaseException,
        Action<InternalException> onInternalException,
        Action<LimitExceededException> onLimitExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdatePackage1Error)} holds no value.");
    }

    private static Task<UpdatePackage1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdatePackage1Error> Response { get; } = new(Create);
}
