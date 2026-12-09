using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class UntagResourceAmazonOpenSearchServiceOperationsApiError : ApiError
{
    private readonly Optional<OsisAccessDeniedException> _osisAccessDeniedExceptionValue;

    private readonly Optional<OsisDisabledOperationException> _osisDisabledOperationExceptionValue;

    private readonly Optional<OsisInternalException> _osisInternalExceptionValue;

    private readonly Optional<OsisResourceNotFoundException> _osisResourceNotFoundExceptionValue;

    private readonly Optional<OsisValidationException> _osisValidationExceptionValue;

    private UntagResourceAmazonOpenSearchServiceOperationsApiError(Optional<OsisAccessDeniedException> osisAccessDeniedExceptionValue,
        Optional<OsisDisabledOperationException> osisDisabledOperationExceptionValue,
        Optional<OsisInternalException> osisInternalExceptionValue,
        Optional<OsisResourceNotFoundException> osisResourceNotFoundExceptionValue,
        Optional<OsisValidationException> osisValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _osisAccessDeniedExceptionValue = osisAccessDeniedExceptionValue;
        _osisDisabledOperationExceptionValue = osisDisabledOperationExceptionValue;
        _osisInternalExceptionValue = osisInternalExceptionValue;
        _osisResourceNotFoundExceptionValue = osisResourceNotFoundExceptionValue;
        _osisValidationExceptionValue = osisValidationExceptionValue;
    }

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsOsisAccessDeniedException(OsisAccessDeniedException value) =>
        new(Optional<OsisAccessDeniedException>.Some(value), default, default, default, default, default);

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsOsisDisabledOperationException(OsisDisabledOperationException value) =>
        new(default, Optional<OsisDisabledOperationException>.Some(value), default, default, default, default);

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsOsisInternalException(OsisInternalException value) =>
        new(default, default, Optional<OsisInternalException>.Some(value), default, default, default);

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsOsisResourceNotFoundException(OsisResourceNotFoundException value) =>
        new(default, default, default, Optional<OsisResourceNotFoundException>.Some(value), default, default);

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsOsisValidationException(OsisValidationException value) =>
        new(default, default, default, default, Optional<OsisValidationException>.Some(value), default);

    private static UntagResourceAmazonOpenSearchServiceOperationsApiError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value) =>
        _osisAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value) =>
        _osisDisabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value) =>
        _osisInternalExceptionValue.TryGetValue(out value);

    public bool TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value) =>
        _osisResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value) =>
        _osisValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OsisAccessDeniedException, TResult> onOsisAccessDeniedException,
        Func<OsisDisabledOperationException, TResult> onOsisDisabledOperationException,
        Func<OsisInternalException, TResult> onOsisInternalException,
        Func<OsisResourceNotFoundException, TResult> onOsisResourceNotFoundException,
        Func<OsisValidationException, TResult> onOsisValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOsisAccessDeniedException(
                out var osisAccessDeniedExceptionValue) => onOsisAccessDeniedException(osisAccessDeniedExceptionValue),
            _ when TryGetOsisDisabledOperationException(
                out var osisDisabledOperationExceptionValue) => onOsisDisabledOperationException(
                osisDisabledOperationExceptionValue),
            _ when TryGetOsisInternalException(out var osisInternalExceptionValue) => onOsisInternalException(
                osisInternalExceptionValue),
            _ when TryGetOsisResourceNotFoundException(
                out var osisResourceNotFoundExceptionValue) => onOsisResourceNotFoundException(
                osisResourceNotFoundExceptionValue),
            _ when TryGetOsisValidationException(out var osisValidationExceptionValue) => onOsisValidationException(
                osisValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(UntagResourceAmazonOpenSearchServiceOperationsApiError)} holds no value.")
        };

    public void Match(Action<OsisAccessDeniedException> onOsisAccessDeniedException,
        Action<OsisDisabledOperationException> onOsisDisabledOperationException,
        Action<OsisInternalException> onOsisInternalException,
        Action<OsisResourceNotFoundException> onOsisResourceNotFoundException,
        Action<OsisValidationException> onOsisValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetOsisAccessDeniedException(out var osisAccessDeniedExceptionValue)) onOsisAccessDeniedException(
            osisAccessDeniedExceptionValue);
        else if (TryGetOsisDisabledOperationException(
            out var osisDisabledOperationExceptionValue)) onOsisDisabledOperationException(
            osisDisabledOperationExceptionValue);
        else if (TryGetOsisInternalException(out var osisInternalExceptionValue)) onOsisInternalException(
            osisInternalExceptionValue);
        else if (TryGetOsisResourceNotFoundException(
            out var osisResourceNotFoundExceptionValue)) onOsisResourceNotFoundException(
            osisResourceNotFoundExceptionValue);
        else if (TryGetOsisValidationException(out var osisValidationExceptionValue)) onOsisValidationException(
            osisValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(UntagResourceAmazonOpenSearchServiceOperationsApiError)} holds no value.");
    }

    private static Task<UntagResourceAmazonOpenSearchServiceOperationsApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OsisValidationException>().As(AsOsisValidationException),
            403 => response.Json<OsisAccessDeniedException>().As(AsOsisAccessDeniedException),
            404 => response.Json<OsisResourceNotFoundException>().As(AsOsisResourceNotFoundException),
            409 => response.Json<OsisDisabledOperationException>().As(AsOsisDisabledOperationException),
            500 => response.Json<OsisInternalException>().As(AsOsisInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagResourceAmazonOpenSearchServiceOperationsApiError> Response { get; } = new(
        Create);
}
