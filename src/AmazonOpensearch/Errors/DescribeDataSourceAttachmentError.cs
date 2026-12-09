using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOpensearch.Core.ErrorResponse;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models;

namespace AmazonOpensearch.Errors;

public sealed class DescribeDataSourceAttachmentError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<DisabledOperationException> _disabledOperationExceptionValue;

    private readonly Optional<InternalException> _internalExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private DescribeDataSourceAttachmentError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<DisabledOperationException> disabledOperationExceptionValue,
        Optional<InternalException> internalExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _disabledOperationExceptionValue = disabledOperationExceptionValue;
        _internalExceptionValue = internalExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static DescribeDataSourceAttachmentError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static DescribeDataSourceAttachmentError AsDisabledOperationException(DisabledOperationException value) =>
        new(default, Optional<DisabledOperationException>.Some(value), default, default, default);

    private static DescribeDataSourceAttachmentError AsInternalException(InternalException value) =>
        new(default, default, Optional<InternalException>.Some(value), default, default);

    private static DescribeDataSourceAttachmentError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static DescribeDataSourceAttachmentError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value) =>
        _disabledOperationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalException([NotNullWhen(true)] out InternalException? value) =>
        _internalExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<DisabledOperationException, TResult> onDisabledOperationException,
        Func<InternalException, TResult> onInternalException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetDisabledOperationException(
                out var disabledOperationExceptionValue) => onDisabledOperationException(
                disabledOperationExceptionValue),
            _ when TryGetInternalException(out var internalExceptionValue) => onInternalException(
                internalExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeDataSourceAttachmentError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<DisabledOperationException> onDisabledOperationException,
        Action<InternalException> onInternalException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetDisabledOperationException(
            out var disabledOperationExceptionValue)) onDisabledOperationException(disabledOperationExceptionValue);
        else if (TryGetInternalException(out var internalExceptionValue)) onInternalException(internalExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeDataSourceAttachmentError)} holds no value.");
    }

    private static Task<DescribeDataSourceAttachmentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<DisabledOperationException>().As(AsDisabledOperationException),
            500 => response.Json<InternalException>().As(AsInternalException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeDataSourceAttachmentError> Response { get; } = new(Create);
}
