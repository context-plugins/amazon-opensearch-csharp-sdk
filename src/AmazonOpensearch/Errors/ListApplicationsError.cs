using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class ListApplicationsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private ListApplicationsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BaseException> baseExceptionValue,
        Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _baseExceptionValue = baseExceptionValue;
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static ListApplicationsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static ListApplicationsError AsBaseException(BaseException value) =>
        new(default, Optional<BaseException>.Some(value), default, default, default);

    private static ListApplicationsError AsDisabledOperationException(DisabledOperationException value) =>
        new(default, default, Optional<DisabledOperationException>.Some(value), default, default);

    private static ListApplicationsError AsInternalException(InternalException value) =>
        new(default, default, default, Optional<InternalException>.Some(value), default);

    private static ListApplicationsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BaseException, TResult> onBaseException,
        Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListApplicationsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BaseException> onBaseException,
        Action<DisabledOperationException> onDisabledOperationException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetDisabledOperationException(
            out var disabledOperationExceptionValue)) onDisabledOperationException(disabledOperationExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListApplicationsError)} holds no value.");
    }

    private static Task<ListApplicationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListApplicationsError> Response { get; } = new(Create);
}
