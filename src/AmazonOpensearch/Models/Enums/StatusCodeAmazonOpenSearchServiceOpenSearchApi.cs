using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status code for the outbound connection. Can be one of the following: VALIDATING - The outbound connection request is being validated. VALIDATION_FAILED - Validation failed for the connection request. PENDING_ACCEPTANCE: Outbound connection request is validated and is not yet accepted by the remote domain owner. APPROVED - Outbound connection has been approved by the remote domain owner for getting provisioned. PROVISIONING - Outbound connection request is in process. ACTIVE - Outbound connection is active and ready to use. REJECTING - Outbound connection rejection by remote domain owner i
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeAmazonOpenSearchServiceOpenSearchApi>))]
public sealed class StatusCodeAmazonOpenSearchServiceOpenSearchApi : OpenStringEnum<StatusCodeAmazonOpenSearchServiceOpenSearchApi>
{
    private StatusCodeAmazonOpenSearchServiceOpenSearchApi(string value) : base(value)
    {
    }

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Validating = new("VALIDATING");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi ValidationFailed = new("VALIDATION_FAILED");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi PendingAcceptance = new("PENDING_ACCEPTANCE");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Approved = new("APPROVED");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Provisioning = new("PROVISIONING");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Active = new("ACTIVE");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Rejecting = new("REJECTING");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Rejected = new("REJECTED");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Deleting = new("DELETING");

    public static readonly StatusCodeAmazonOpenSearchServiceOpenSearchApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onValidating,
        Func<TResult> onValidationFailed,
        Func<TResult> onPendingAcceptance,
        Func<TResult> onApproved,
        Func<TResult> onProvisioning,
        Func<TResult> onActive,
        Func<TResult> onRejecting,
        Func<TResult> onRejected,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Validating => onValidating(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Approved => onApproved(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Active => onActive(),
            _ when this == Rejecting => onRejecting(),
            _ when this == Rejected => onRejected(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidating,
        Action onValidationFailed,
        Action onPendingAcceptance,
        Action onApproved,
        Action onProvisioning,
        Action onActive,
        Action onRejecting,
        Action onRejected,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Validating) onValidating();
        else if (this == ValidationFailed) onValidationFailed();
        else if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Approved) onApproved();
        else if (this == Provisioning) onProvisioning();
        else if (this == Active) onActive();
        else if (this == Rejecting) onRejecting();
        else if (this == Rejected) onRejected();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
