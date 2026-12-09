using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class AssociatePackageAmazonOpenSearchServicePackagesApiError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private AssociatePackageAmazonOpenSearchServicePackagesApiError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BaseException> baseExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _baseExceptionValue = baseExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static AssociatePackageAmazonOpenSearchServicePackagesApiError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static AssociatePackageAmazonOpenSearchServicePackagesApiError AsBaseException(BaseException value) =>
        new(default, Optional<BaseException>.Some(value), default, default, default);

    private static AssociatePackageAmazonOpenSearchServicePackagesApiError AsConflictException(ConflictException value) =>
        new(default, default, Optional<ConflictException>.Some(value), default, default);

    private static AssociatePackageAmazonOpenSearchServicePackagesApiError AsInternalException(InternalException value) =>
        new(default, default, default, Optional<InternalException>.Some(value), default);

    private static AssociatePackageAmazonOpenSearchServicePackagesApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BaseException, TResult> onBaseException,
        Func<ConflictException, TResult> onConflictException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(AssociatePackageAmazonOpenSearchServicePackagesApiError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BaseException> onBaseException,
        Action<ConflictException> onConflictException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(AssociatePackageAmazonOpenSearchServicePackagesApiError)} holds no value.");
    }

    private static Task<AssociatePackageAmazonOpenSearchServicePackagesApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssociatePackageAmazonOpenSearchServicePackagesApiError> Response { get; } = new(
        Create);
}
