using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class ListDomainNames1Error : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private ListDomainNames1Error(Optional<BaseException> baseExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
    }

    private static ListDomainNames1Error AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default);

    private static ListDomainNames1Error AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListDomainNames1Error)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException, Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListDomainNames1Error)} holds no value.");
    }

    private static Task<ListDomainNames1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListDomainNames1Error> Response { get; } = new(Create);
}
