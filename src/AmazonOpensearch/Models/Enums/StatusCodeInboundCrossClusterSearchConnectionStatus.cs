using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state code for inbound connection. This can be one of the following: PENDING_ACCEPTANCE: Inbound connection is not yet accepted by destination domain owner. APPROVED: Inbound connection is pending acceptance by destination domain owner. REJECTING: Inbound connection rejection is in process. REJECTED: Inbound connection is rejected. DELETING: Inbound connection deletion is in progress. DELETED: Inbound connection is deleted and cannot be used further.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeInboundCrossClusterSearchConnectionStatus>))]
public sealed class StatusCodeInboundCrossClusterSearchConnectionStatus : OpenStringEnum<StatusCodeInboundCrossClusterSearchConnectionStatus>
{
    private StatusCodeInboundCrossClusterSearchConnectionStatus(string value) : base(value)
    {
    }

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus PendingAcceptance = new(
        "PENDING_ACCEPTANCE");

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus Approved = new("APPROVED");

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus Rejecting = new("REJECTING");

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus Rejected = new("REJECTED");

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus Deleting = new("DELETING");

    public static readonly StatusCodeInboundCrossClusterSearchConnectionStatus Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
        Func<TResult> onApproved,
        Func<TResult> onRejecting,
        Func<TResult> onRejected,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Approved => onApproved(),
            _ when this == Rejecting => onRejecting(),
            _ when this == Rejected => onRejected(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAcceptance,
        Action onApproved,
        Action onRejecting,
        Action onRejected,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Approved) onApproved();
        else if (this == Rejecting) onRejecting();
        else if (this == Rejected) onRejected();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
