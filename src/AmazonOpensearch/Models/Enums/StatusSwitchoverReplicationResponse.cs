using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state of the replication relationship. This is SWITCHING_OVER while the promotion is in progress.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSwitchoverReplicationResponse>))]
public sealed class StatusSwitchoverReplicationResponse : OpenStringEnum<StatusSwitchoverReplicationResponse>
{
    private StatusSwitchoverReplicationResponse(string value) : base(value)
    {
    }

    public static readonly StatusSwitchoverReplicationResponse PendingSetup = new("PENDING_SETUP");

    public static readonly StatusSwitchoverReplicationResponse Active = new("ACTIVE");

    public static readonly StatusSwitchoverReplicationResponse SwitchingOver = new("SWITCHING_OVER");

    public static readonly StatusSwitchoverReplicationResponse FailingOver = new("FAILING_OVER");

    public static readonly StatusSwitchoverReplicationResponse PendingRemoval = new("PENDING_REMOVAL");

    public static readonly StatusSwitchoverReplicationResponse Detached = new("DETACHED");

    public static readonly StatusSwitchoverReplicationResponse Ejected = new("EJECTED");

    public static readonly StatusSwitchoverReplicationResponse Failed = new("FAILED");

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
