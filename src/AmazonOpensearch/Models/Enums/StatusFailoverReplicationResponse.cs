using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The state of the replication relationship. This is FAILING_OVER while the promotion is in progress.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFailoverReplicationResponse>))]
public sealed class StatusFailoverReplicationResponse : OpenStringEnum<StatusFailoverReplicationResponse>
{
    private StatusFailoverReplicationResponse(string value) : base(value)
    {
    }

    public static readonly StatusFailoverReplicationResponse PendingSetup = new("PENDING_SETUP");

    public static readonly StatusFailoverReplicationResponse Active = new("ACTIVE");

    public static readonly StatusFailoverReplicationResponse SwitchingOver = new("SWITCHING_OVER");

    public static readonly StatusFailoverReplicationResponse FailingOver = new("FAILING_OVER");

    public static readonly StatusFailoverReplicationResponse PendingRemoval = new("PENDING_REMOVAL");

    public static readonly StatusFailoverReplicationResponse Detached = new("DETACHED");

    public static readonly StatusFailoverReplicationResponse Ejected = new("EJECTED");

    public static readonly StatusFailoverReplicationResponse Failed = new("FAILED");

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
