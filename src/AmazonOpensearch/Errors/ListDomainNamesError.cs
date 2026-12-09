using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class ListDomainNamesError : ApiError
{
    private readonly Optional<BaseException> _baseExceptionValue;

    private ListDomainNamesError(Optional<BaseException> baseExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _baseExceptionValue = baseExceptionValue;
    }

    private static ListDomainNamesError AsBaseException(BaseException value) =>
        new(Optional<BaseException>.Some(value), default);

    private static ListDomainNamesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetBaseException([NotNullWhen(true)] out BaseException? value) =>
        _baseExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BaseException, TResult> onBaseException, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBaseException(out var baseExceptionValue) => onBaseException(baseExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListDomainNamesError)} holds no value.")
        };

    public void Match(Action<BaseException> onBaseException, Action<RawError> otherwise)
    {
        if (TryGetBaseException(out var baseExceptionValue)) onBaseException(baseExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListDomainNamesError)} holds no value.");
    }

    private static Task<ListDomainNamesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BaseException>().As(AsBaseException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListDomainNamesError> Response { get; } = new(Create);
}
