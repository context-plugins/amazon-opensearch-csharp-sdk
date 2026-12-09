using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current state of the Availability Zone. Current options are Active and StandBy. Active - Data nodes in the Availability Zone are in use. StandBy - Data nodes in the Availability Zone are in a standby state. NotAvailable - Unable to retrieve information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ZoneStatus>))]
public sealed class ZoneStatus : OpenStringEnum<ZoneStatus>
{
    private ZoneStatus(string value) : base(value)
    {
    }

    public static readonly ZoneStatus Active = new("Active");

    public static readonly ZoneStatus StandBy = new("StandBy");

    public static readonly ZoneStatus NotAvailable = new("NotAvailable");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStandBy,
        Func<TResult> onNotAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StandBy => onStandBy(),
            _ when this == NotAvailable => onNotAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onStandBy, Action onNotAvailable, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StandBy) onStandBy();
        else if (this == NotAvailable) onNotAvailable();
        else otherwise(Value);
    }
}
