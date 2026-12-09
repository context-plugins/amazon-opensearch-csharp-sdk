using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class DescribeDomainNodesError : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private readonly Optional<DependencyFailureException> _dependencyFailureExceptionValue;

    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private DescribeDomainNodesError(Optional<BaseException> baseExceptionValue,
        Optional<DependencyFailureException> dependencyFailureExceptionValue,
        Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
        _dependencyFailureExceptionValue = dependencyFailureExceptionValue;
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
        _internalExceptionValue = internalExceptionValue;
    }

    private static DescribeDomainNodesError AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default, default, default, default);

    private static DescribeDomainNodesError AsDependencyFailureException(DependencyFailureException value) =>
        new(default, Optional<DependencyFailureException>.Some(value), default, default, default);

    private static DescribeDomainNodesError AsDisabledOperationException(DisabledOperationException value) =>
        new(default, default, Optional<DisabledOperationException>.Some(value), default, default);

    private static DescribeDomainNodesError AsInternalException(InternalException value) =>
        new(default, default, default, Optional<InternalException>.Some(value), default);

    private static DescribeDomainNodesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public bool TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value) =>
        _dependencyFailureExceptionValue.TryGetValue(out value);

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException,
        Func<DependencyFailureException, TResult> onDependencyFailureException,
        Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<InternalException, TResult> onInternalException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetDependencyFailureException(
                out var dependencyFailureExceptionValue) => onDependencyFailureException(
                dependencyFailureExceptionValue),
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeDomainNodesError)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException,
        Action<DependencyFailureException> onDependencyFailureException,
        Action<DisabledOperationException> onDisabledOperationException,
        Action<InternalException> onInternalException,
        Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetDependencyFailureException(
            out var dependencyFailureExceptionValue)) onDependencyFailureException(dependencyFailureExceptionValue);
        else if (TryGetDisabledOperationException(
            out var disabledOperationExceptionValue)) onDisabledOperationException(disabledOperationExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeDomainNodesError)} holds no value.");
    }

    private static Task<DescribeDomainNodesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            424 => response.Json<DependencyFailureException>().As(AsDependencyFailureException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeDomainNodesError> Response { get; } = new(Create);
}
