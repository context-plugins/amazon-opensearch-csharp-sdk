using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class UpdateScheduledActionError : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private UpdateScheduledActionError(Optional<BaseException> baseExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static UpdateScheduledActionError AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default, default, default);

    private static UpdateScheduledActionError AsConflictException(ConflictException value) =>
        new(default, Optional<ConflictException>.Some(value), default, default);

    private static UpdateScheduledActionError AsInternalException(InternalException value) =>
        new(default, default, Optional<InternalException>.Some(value), default);

    private static UpdateScheduledActionError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException,
        Func<ConflictException, TResult> onConflictException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateScheduledActionError)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException,
        Action<ConflictException> onConflictException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateScheduledActionError)} holds no value.");
    }

    private static Task<UpdateScheduledActionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateScheduledActionError> Response { get; } = new(Create);
}
