using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class CreateOutboundCrossClusterSearchConnectionError : ApiError
{
    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private CreateOutboundCrossClusterSearchConnectionError(Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static CreateOutboundCrossClusterSearchConnectionError AsDisabledOperationException(DisabledOperationException value) =>
        new(Optional<DisabledOperationException>.Some(value), default, default);

    private static CreateOutboundCrossClusterSearchConnectionError AsInternalException(InternalException value) =>
        new(default, Optional<InternalException>.Some(value), default);

    private static CreateOutboundCrossClusterSearchConnectionError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CreateOutboundCrossClusterSearchConnectionError)} holds no value.")
        };

    public void Match(Action<DisabledOperationException> onDisabledOperationException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetDisabledOperationException(out var disabledOperationExceptionValue)) onDisabledOperationException(
            disabledOperationExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(CreateOutboundCrossClusterSearchConnectionError)} holds no value.");
    }

    private static Task<CreateOutboundCrossClusterSearchConnectionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateOutboundCrossClusterSearchConnectionError> Response { get; } = new(Create);
}
