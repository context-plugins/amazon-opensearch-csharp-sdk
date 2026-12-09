using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class RevokePipelineEndpointConnectionsError : ApiError
{
    private readonly Optional<OsisAccessDeniedException> _osisAccessDeniedExceptionValue;

    private readonly Optional<OsisDisabledOperationException> _osisDisabledOperationExceptionValue;

    private readonly Optional<OsisInternalException> _osisInternalExceptionValue;

    private readonly Optional<OsisValidationException> _osisValidationExceptionValue;

    private RevokePipelineEndpointConnectionsError(Optional<OsisAccessDeniedException> osisAccessDeniedExceptionValue,
        Optional<OsisDisabledOperationException> osisDisabledOperationExceptionValue,
        Optional<OsisInternalException> osisInternalExceptionValue,
        Optional<OsisValidationException> osisValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _osisAccessDeniedExceptionValue = osisAccessDeniedExceptionValue;
        _osisDisabledOperationExceptionValue = osisDisabledOperationExceptionValue;
        _osisInternalExceptionValue = osisInternalExceptionValue;
        _osisValidationExceptionValue = osisValidationExceptionValue;
    }

    private static RevokePipelineEndpointConnectionsError AsOsisAccessDeniedException(OsisAccessDeniedException value) =>
        new(Optional<OsisAccessDeniedException>.Some(value), default, default, default, default);

    private static RevokePipelineEndpointConnectionsError AsOsisDisabledOperationException(OsisDisabledOperationException value) =>
        new(default, Optional<OsisDisabledOperationException>.Some(value), default, default, default);

    private static RevokePipelineEndpointConnectionsError AsOsisInternalException(OsisInternalException value) =>
        new(default, default, Optional<OsisInternalException>.Some(value), default, default);

    private static RevokePipelineEndpointConnectionsError AsOsisValidationException(OsisValidationException value) =>
        new(default, default, default, Optional<OsisValidationException>.Some(value), default);

    private static RevokePipelineEndpointConnectionsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value) =>
        _osisAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value) =>
        _osisDisabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value) =>
        _osisInternalExceptionValue.TryGetValue(out value);

    public bool TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value) =>
        _osisValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OsisAccessDeniedException, TResult> onOsisAccessDeniedException,
        Func<OsisDisabledOperationException, TResult> onOsisDisabledOperationException,
        Func<OsisInternalException, TResult> onOsisInternalException,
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
            _ when TryGetOsisValidationException(out var osisValidationExceptionValue) => onOsisValidationException(
                osisValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(RevokePipelineEndpointConnectionsError)} holds no value.")
        };

    public void Match(Action<OsisAccessDeniedException> onOsisAccessDeniedException,
        Action<OsisDisabledOperationException> onOsisDisabledOperationException,
        Action<OsisInternalException> onOsisInternalException,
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
        else if (TryGetOsisValidationException(out var osisValidationExceptionValue)) onOsisValidationException(
            osisValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RevokePipelineEndpointConnectionsError)} holds no value.");
    }

    private static Task<RevokePipelineEndpointConnectionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OsisValidationException>().As(AsOsisValidationException),
            403 => response.Json<OsisAccessDeniedException>().As(AsOsisAccessDeniedException),
            409 => response.Json<OsisDisabledOperationException>().As(AsOsisDisabledOperationException),
            500 => response.Json<OsisInternalException>().As(AsOsisInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RevokePipelineEndpointConnectionsError> Response { get; } = new(Create);
}
