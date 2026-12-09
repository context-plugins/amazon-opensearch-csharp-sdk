using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class RejectInboundCrossClusterSearchConnection2Error : ApiError
{
    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private RejectInboundCrossClusterSearchConnection2Error(Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
    }

    private static RejectInboundCrossClusterSearchConnection2Error AsDisabledOperationException(DisabledOperationException value) =>
        new(Optional<DisabledOperationException>.Some(value), default);

    private static RejectInboundCrossClusterSearchConnection2Error AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(RejectInboundCrossClusterSearchConnection2Error)} holds no value.")
        };

    public void Match(Action<DisabledOperationException> onDisabledOperationException, Action<RawError> otherwise)
    {
        if (TryGetDisabledOperationException(out var disabledOperationExceptionValue)) onDisabledOperationException(
            disabledOperationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(RejectInboundCrossClusterSearchConnection2Error)} holds no value.");
    }

    private static Task<RejectInboundCrossClusterSearchConnection2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RejectInboundCrossClusterSearchConnection2Error> Response { get; } = new(Create);
}
