using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state of the replication relationship. This is PENDING_REMOVAL while replication is being stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRemoveReplicationPeerResponse>))]
public sealed class StatusRemoveReplicationPeerResponse : OpenStringEnum<StatusRemoveReplicationPeerResponse>
{
    private StatusRemoveReplicationPeerResponse(string value) : base(value)
    {
    }

    public static readonly StatusRemoveReplicationPeerResponse PendingSetup = new("PENDING_SETUP");

    public static readonly StatusRemoveReplicationPeerResponse Active = new("ACTIVE");

    public static readonly StatusRemoveReplicationPeerResponse SwitchingOver = new("SWITCHING_OVER");

    public static readonly StatusRemoveReplicationPeerResponse FailingOver = new("FAILING_OVER");

    public static readonly StatusRemoveReplicationPeerResponse PendingRemoval = new("PENDING_REMOVAL");

    public static readonly StatusRemoveReplicationPeerResponse Detached = new("DETACHED");

    public static readonly StatusRemoveReplicationPeerResponse Ejected = new("EJECTED");

    public static readonly StatusRemoveReplicationPeerResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPendingSetup,
        Func<TResult> onActive,
        Func<TResult> onSwitchingOver,
        Func<TResult> onFailingOver,
        Func<TResult> onPendingRemoval,
        Func<TResult> onDetached,
        Func<TResult> onEjected,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingSetup => onPendingSetup(),
            _ when this == Active => onActive(),
            _ when this == SwitchingOver => onSwitchingOver(),
            _ when this == FailingOver => onFailingOver(),
            _ when this == PendingRemoval => onPendingRemoval(),
            _ when this == Detached => onDetached(),
            _ when this == Ejected => onEjected(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingSetup,
        Action onActive,
        Action onSwitchingOver,
        Action onFailingOver,
        Action onPendingRemoval,
        Action onDetached,
        Action onEjected,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == PendingSetup) onPendingSetup();
        else if (this == Active) onActive();
        else if (this == SwitchingOver) onSwitchingOver();
        else if (this == FailingOver) onFailingOver();
        else if (this == PendingRemoval) onPendingRemoval();
        else if (this == Detached) onDetached();
        else if (this == Ejected) onEjected();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
