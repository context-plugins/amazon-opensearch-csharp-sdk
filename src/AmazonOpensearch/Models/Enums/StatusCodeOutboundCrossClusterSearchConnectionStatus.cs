using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state code for outbound connection. This can be one of the following: VALIDATING: The outbound connection request is being validated. VALIDATION_FAILED: Validation failed for the connection request. PENDING_ACCEPTANCE: Outbound connection request is validated and is not yet accepted by destination domain owner. PROVISIONING: Outbound connection request is in process. ACTIVE: Outbound connection is active and ready to use. REJECTED: Outbound connection request is rejected by destination domain owner. DELETING: Outbound connection deletion is in progress. DELETED: Outbound connection is dele
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeOutboundCrossClusterSearchConnectionStatus>))]
public sealed class StatusCodeOutboundCrossClusterSearchConnectionStatus : OpenStringEnum<StatusCodeOutboundCrossClusterSearchConnectionStatus>
{
    private StatusCodeOutboundCrossClusterSearchConnectionStatus(string value) : base(value)
    {
    }

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus PendingAcceptance = new(
        "PENDING_ACCEPTANCE");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Validating = new("VALIDATING");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus ValidationFailed = new(
        "VALIDATION_FAILED");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Provisioning = new("PROVISIONING");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Active = new("ACTIVE");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Rejected = new("REJECTED");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Deleting = new("DELETING");

    public static readonly StatusCodeOutboundCrossClusterSearchConnectionStatus Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
        Func<TResult> onValidating,
        Func<TResult> onValidationFailed,
        Func<TResult> onProvisioning,
        Func<TResult> onActive,
        Func<TResult> onRejected,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Validating => onValidating(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Active => onActive(),
            _ when this == Rejected => onRejected(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAcceptance,
        Action onValidating,
        Action onValidationFailed,
        Action onProvisioning,
        Action onActive,
        Action onRejected,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Validating) onValidating();
        else if (this == ValidationFailed) onValidationFailed();
        else if (this == Provisioning) onProvisioning();
        else if (this == Active) onActive();
        else if (this == Rejected) onRejected();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
