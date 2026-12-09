using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class ListPipelineBlueprintsError : ApiError
{
    private readonly Optional<OsisAccessDeniedException> _osisAccessDeniedExceptionValue;

    private readonly Optional<OsisDisabledOperationException> _osisDisabledOperationExceptionValue;

    private readonly Optional<OsisInternalException> _osisInternalExceptionValue;

    private readonly Optional<OsisInvalidPaginationTokenException> _osisInvalidPaginationTokenExceptionValue;

    private ListPipelineBlueprintsError(Optional<OsisAccessDeniedException> osisAccessDeniedExceptionValue,
        Optional<OsisDisabledOperationException> osisDisabledOperationExceptionValue,
        Optional<OsisInternalException> osisInternalExceptionValue,
        Optional<OsisInvalidPaginationTokenException> osisInvalidPaginationTokenExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _osisAccessDeniedExceptionValue = osisAccessDeniedExceptionValue;
        _osisDisabledOperationExceptionValue = osisDisabledOperationExceptionValue;
        _osisInternalExceptionValue = osisInternalExceptionValue;
        _osisInvalidPaginationTokenExceptionValue = osisInvalidPaginationTokenExceptionValue;
    }

    private static ListPipelineBlueprintsError AsOsisAccessDeniedException(OsisAccessDeniedException value) =>
        new(Optional<OsisAccessDeniedException>.Some(value), default, default, default, default);

    private static ListPipelineBlueprintsError AsOsisDisabledOperationException(OsisDisabledOperationException value) =>
        new(default, Optional<OsisDisabledOperationException>.Some(value), default, default, default);

    private static ListPipelineBlueprintsError AsOsisInternalException(OsisInternalException value) =>
        new(default, default, Optional<OsisInternalException>.Some(value), default, default);

    private static ListPipelineBlueprintsError AsOsisInvalidPaginationTokenException(OsisInvalidPaginationTokenException value) =>
        new(default, default, default, Optional<OsisInvalidPaginationTokenException>.Some(value), default);

    private static ListPipelineBlueprintsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value) =>
        _osisAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value) =>
        _osisDisabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value) =>
        _osisInternalExceptionValue.TryGetValue(out value);

    public bool TryGetOsisInvalidPaginationTokenException([NotNullWhen(true)] out OsisInvalidPaginationTokenException? value) =>
        _osisInvalidPaginationTokenExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OsisAccessDeniedException, TResult> onOsisAccessDeniedException,
        Func<OsisDisabledOperationException, TResult> onOsisDisabledOperationException,
        Func<OsisInternalException, TResult> onOsisInternalException,
        Func<OsisInvalidPaginationTokenException, TResult> onOsisInvalidPaginationTokenException,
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
            _ when TryGetOsisInvalidPaginationTokenException(
                out var osisInvalidPaginationTokenExceptionValue) => onOsisInvalidPaginationTokenException(
                osisInvalidPaginationTokenExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListPipelineBlueprintsError)} holds no value.")
        };

    public void Match(Action<OsisAccessDeniedException> onOsisAccessDeniedException,
        Action<OsisDisabledOperationException> onOsisDisabledOperationException,
        Action<OsisInternalException> onOsisInternalException,
        Action<OsisInvalidPaginationTokenException> onOsisInvalidPaginationTokenException,
        Action<RawError> otherwise)
    {
        if (TryGetOsisAccessDeniedException(out var osisAccessDeniedExceptionValue)) onOsisAccessDeniedException(
            osisAccessDeniedExceptionValue);
        else if (TryGetOsisDisabledOperationException(
            out var osisDisabledOperationExceptionValue)) onOsisDisabledOperationException(
            osisDisabledOperationExceptionValue);
        else if (TryGetOsisInternalException(out var osisInternalExceptionValue)) onOsisInternalException(
            osisInternalExceptionValue);
        else if (TryGetOsisInvalidPaginationTokenException(
            out var osisInvalidPaginationTokenExceptionValue)) onOsisInvalidPaginationTokenException(
            osisInvalidPaginationTokenExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListPipelineBlueprintsError)} holds no value.");
    }

    private static Task<ListPipelineBlueprintsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OsisInvalidPaginationTokenException>().As(AsOsisInvalidPaginationTokenException),
            403 => response.Json<OsisAccessDeniedException>().As(AsOsisAccessDeniedException),
            409 => response.Json<OsisDisabledOperationException>().As(AsOsisDisabledOperationException),
            500 => response.Json<OsisInternalException>().As(AsOsisInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListPipelineBlueprintsError> Response { get; } = new(Create);
}
