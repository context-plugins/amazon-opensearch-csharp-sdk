using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class DescribeOutboundCrossClusterSearchConnectionsError : ApiError
{
    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private readonly Optional<InvalidPaginationTokenException> _invalidPaginationTokenExceptionValue;

    private DescribeOutboundCrossClusterSearchConnectionsError(Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<InvalidPaginationTokenException> invalidPaginationTokenExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
        _invalidPaginationTokenExceptionValue = invalidPaginationTokenExceptionValue;
    }

    private static DescribeOutboundCrossClusterSearchConnectionsError AsDisabledOperationException(DisabledOperationException value) =>
        new(Optional<DisabledOperationException>.Some(value), default, default);

    private static DescribeOutboundCrossClusterSearchConnectionsError AsInvalidPaginationTokenException(InvalidPaginationTokenException value) =>
        new(default, Optional<InvalidPaginationTokenException>.Some(value), default);

    private static DescribeOutboundCrossClusterSearchConnectionsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidPaginationTokenException([NotNullWhen(true)] out InvalidPaginationTokenException? value) =>
        _invalidPaginationTokenExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<InvalidPaginationTokenException, TResult> onInvalidPaginationTokenException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetInvalidPaginationTokenException(
                out var invalidPaginationTokenExceptionValue) => onInvalidPaginationTokenException(
                invalidPaginationTokenExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeOutboundCrossClusterSearchConnectionsError)} holds no value.")
        };

    public void Match(Action<DisabledOperationException> onDisabledOperationException,
        Action<InvalidPaginationTokenException> onInvalidPaginationTokenException,
        Action<RawError> otherwise)
    {
        if (TryGetDisabledOperationException(out var disabledOperationExceptionValue)) onDisabledOperationException(
            disabledOperationExceptionValue);
        else if (TryGetInvalidPaginationTokenException(
            out var invalidPaginationTokenExceptionValue)) onInvalidPaginationTokenException(
            invalidPaginationTokenExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DescribeOutboundCrossClusterSearchConnectionsError)} holds no value.");
    }

    private static Task<DescribeOutboundCrossClusterSearchConnectionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidPaginationTokenException>().As(AsInvalidPaginationTokenException),
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeOutboundCrossClusterSearchConnectionsError> Response { get; } = new(
        Create);
}
