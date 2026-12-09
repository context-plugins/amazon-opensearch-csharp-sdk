using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The status code for the connection. Can be one of the following: PENDING_ACCEPTANCE - Inbound connection is not yet accepted by the remote domain owner. APPROVED: Inbound connection is pending acceptance by the remote domain owner. PROVISIONING: Inbound connection is being provisioned. ACTIVE: Inbound connection is active and ready to use. REJECTING: Inbound connection rejection is in process. REJECTED: Inbound connection is rejected. DELETING: Inbound connection deletion is in progress. DELETED: Inbound connection is deleted and can no longer be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeInboundConnectionStatus>))]
public sealed class StatusCodeInboundConnectionStatus : OpenStringEnum<StatusCodeInboundConnectionStatus>
{
    private StatusCodeInboundConnectionStatus(string value) : base(value)
    {
    }

    public static readonly StatusCodeInboundConnectionStatus PendingAcceptance = new("PENDING_ACCEPTANCE");

    public static readonly StatusCodeInboundConnectionStatus Approved = new("APPROVED");

    public static readonly StatusCodeInboundConnectionStatus Provisioning = new("PROVISIONING");

    public static readonly StatusCodeInboundConnectionStatus Active = new("ACTIVE");

    public static readonly StatusCodeInboundConnectionStatus Rejecting = new("REJECTING");

    public static readonly StatusCodeInboundConnectionStatus Rejected = new("REJECTED");

    public static readonly StatusCodeInboundConnectionStatus Deleting = new("DELETING");

    public static readonly StatusCodeInboundConnectionStatus Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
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

    public void Match(Action onPendingAcceptance,
        Action onApproved,
        Action onProvisioning,
        Action onActive,
        Action onRejecting,
        Action onRejected,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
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
