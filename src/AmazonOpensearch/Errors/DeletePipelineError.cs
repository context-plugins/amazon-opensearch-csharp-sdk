using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class DeletePipelineError : ApiError
{
    private readonly Optional<OsisAccessDeniedException> _osisAccessDeniedExceptionValue;

    private readonly Optional<OsisConflictException> _osisConflictExceptionValue;

    private readonly Optional<OsisInternalException> _osisInternalExceptionValue;

    private readonly Optional<OsisResourceNotFoundException> _osisResourceNotFoundExceptionValue;

    private readonly Optional<OsisValidationException> _osisValidationExceptionValue;

    private DeletePipelineError(Optional<OsisAccessDeniedException> osisAccessDeniedExceptionValue,
        Optional<OsisConflictException> osisConflictExceptionValue,
        Optional<OsisInternalException> osisInternalExceptionValue,
        Optional<OsisResourceNotFoundException> osisResourceNotFoundExceptionValue,
        Optional<OsisValidationException> osisValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _osisAccessDeniedExceptionValue = osisAccessDeniedExceptionValue;
        _osisConflictExceptionValue = osisConflictExceptionValue;
        _osisInternalExceptionValue = osisInternalExceptionValue;
        _osisResourceNotFoundExceptionValue = osisResourceNotFoundExceptionValue;
        _osisValidationExceptionValue = osisValidationExceptionValue;
    }

    private static DeletePipelineError AsOsisAccessDeniedException(OsisAccessDeniedException value) =>
        new(Optional<OsisAccessDeniedException>.Some(value), default, default, default, default, default);

    private static DeletePipelineError AsOsisConflictException(OsisConflictException value) =>
        new(default, Optional<OsisConflictException>.Some(value), default, default, default, default);

    private static DeletePipelineError AsOsisInternalException(OsisInternalException value) =>
        new(default, default, Optional<OsisInternalException>.Some(value), default, default, default);

    private static DeletePipelineError AsOsisResourceNotFoundException(OsisResourceNotFoundException value) =>
        new(default, default, default, Optional<OsisResourceNotFoundException>.Some(value), default, default);

    private static DeletePipelineError AsOsisValidationException(OsisValidationException value) =>
        new(default, default, default, default, Optional<OsisValidationException>.Some(value), default);

    private static DeletePipelineError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value) =>
        _osisAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetOsisConflictException([NotNullWhen(true)] out OsisConflictException? value) =>
        _osisConflictExceptionValue.TryGetValue(out value);

    public bool TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value) =>
        _osisInternalExceptionValue.TryGetValue(out value);

    public bool TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value) =>
        _osisResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value) =>
        _osisValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OsisAccessDeniedException, TResult> onOsisAccessDeniedException,
        Func<OsisConflictException, TResult> onOsisConflictException,
        Func<OsisInternalException, TResult> onOsisInternalException,
        Func<OsisResourceNotFoundException, TResult> onOsisResourceNotFoundException,
        Func<OsisValidationException, TResult> onOsisValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOsisAccessDeniedException(
                out var osisAccessDeniedExceptionValue) => onOsisAccessDeniedException(osisAccessDeniedExceptionValue),
            _ when TryGetOsisConflictException(out var osisConflictExceptionValue) => onOsisConflictException(
                osisConflictExceptionValue),
            _ when TryGetOsisInternalException(out var osisInternalExceptionValue) => onOsisInternalException(
                osisInternalExceptionValue),
            _ when TryGetOsisResourceNotFoundException(
                out var osisResourceNotFoundExceptionValue) => onOsisResourceNotFoundException(
                osisResourceNotFoundExceptionValue),
            _ when TryGetOsisValidationException(out var osisValidationExceptionValue) => onOsisValidationException(
                osisValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeletePipelineError)} holds no value.")
        };

    public void Match(Action<OsisAccessDeniedException> onOsisAccessDeniedException,
        Action<OsisConflictException> onOsisConflictException,
        Action<OsisInternalException> onOsisInternalException,
        Action<OsisResourceNotFoundException> onOsisResourceNotFoundException,
        Action<OsisValidationException> onOsisValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetOsisAccessDeniedException(out var osisAccessDeniedExceptionValue)) onOsisAccessDeniedException(
            osisAccessDeniedExceptionValue);
        else if (TryGetOsisConflictException(out var osisConflictExceptionValue)) onOsisConflictException(
            osisConflictExceptionValue);
        else if (TryGetOsisInternalException(out var osisInternalExceptionValue)) onOsisInternalException(
            osisInternalExceptionValue);
        else if (TryGetOsisResourceNotFoundException(
            out var osisResourceNotFoundExceptionValue)) onOsisResourceNotFoundException(
            osisResourceNotFoundExceptionValue);
        else if (TryGetOsisValidationException(out var osisValidationExceptionValue)) onOsisValidationException(
            osisValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeletePipelineError)} holds no value.");
    }

    private static Task<DeletePipelineError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OsisValidationException>().As(AsOsisValidationException),
            403 => response.Json<OsisAccessDeniedException>().As(AsOsisAccessDeniedException),
            404 => response.Json<OsisResourceNotFoundException>().As(AsOsisResourceNotFoundException),
            409 => response.Json<OsisConflictException>().As(AsOsisConflictException),
            500 => response.Json<OsisInternalException>().As(AsOsisInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeletePipelineError> Response { get; } = new(Create);
}
