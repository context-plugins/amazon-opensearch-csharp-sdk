using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state of the relationship: PENDING_SETUP - replication is being established. ACTIVE - replication is running. SWITCHING_OVER - a planned promotion is in progress. FAILING_OVER - an unplanned promotion is in progress. PENDING_REMOVAL - replication is being stopped. DETACHED - the relationship has ended. EJECTED - a failover promoted the other domain. The former primary keeps the data it had when it was ejected and stays read-only until you remove the peer, or discard that data and pair again. FAILED - setup or teardown could not complete. You can still remove the relationship. A relationshi
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReplicationPeer>))]
public sealed class StatusReplicationPeer : OpenStringEnum<StatusReplicationPeer>
{
    private StatusReplicationPeer(string value) : base(value)
    {
    }

    public static readonly StatusReplicationPeer PendingSetup = new("PENDING_SETUP");

    public static readonly StatusReplicationPeer Active = new("ACTIVE");

    public static readonly StatusReplicationPeer SwitchingOver = new("SWITCHING_OVER");

    public static readonly StatusReplicationPeer FailingOver = new("FAILING_OVER");

    public static readonly StatusReplicationPeer PendingRemoval = new("PENDING_REMOVAL");

    public static readonly StatusReplicationPeer Detached = new("DETACHED");

    public static readonly StatusReplicationPeer Ejected = new("EJECTED");

    public static readonly StatusReplicationPeer Failed = new("FAILED");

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
